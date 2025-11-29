# 🏠 Housekeeping Analytics & Logging Implementation Plan

## 📋 Executive Summary

This document outlines the implementation strategy for a comprehensive analytics and logging system for the Housekeeping module. The system will track order lifecycle metrics, performance data, ratings, and bottleneck detection to provide hotel administrators with actionable insights.

**Estimated Implementation Time:** 3-4 weeks (depending on team size and priorities)

---

## 🎯 Objectives

1. **Track Order Lifecycle Metrics**: Capture detailed timestamps for each status transition
2. **Performance Analytics**: Measure time taken at each stage (acceptance, delivery, completion)
3. **Rating & Feedback Analysis**: Structured storage and analysis of guest ratings
4. **Bottleneck Detection**: Identify where orders get stuck (accepting, delivering, completing)
5. **Dashboard Enrichment**: Display analytical data in the housekeeping dashboard
6. **Operational Insights**: Help hotel owners/admins identify operational issues

---

## 📊 Current State Analysis

### ✅ What Exists Today

**Entity Structure:**
- `HousekeepingRequest` entity with basic timestamps:
  - `RequestedUtc` - When request was created
  - `ScheduledForUtc` - When request is scheduled for
  - `CompletedAtUtc` - When request was completed
- Status tracking: `Pending → Assigned → InProgress → Completed` (with `Cancelled` and `Escalated` options)
- Duration tracking: `EstimatedDurationMinutes` and `ActualDurationMinutes`
- Staff assignment: `AssignedToUserId`

**Rating System:**
- Feedback exists but is stored as unstructured text in `Notes` field
- Rating (1-5) and comments are appended to Notes
- No structured querying or analysis capability

**Dashboard:**
- Basic request listing (Active, Completed, All)
- Status display
- No analytics or performance metrics

### ❌ What's Missing

1. **Detailed Status Transition Logging**
   - No timestamps for when status changed from Pending → Assigned
   - No timestamps for when status changed from Assigned → InProgress
   - No record of who changed the status
   - No duration calculation per status stage

2. **Structured Rating Storage**
   - Ratings stored in Notes (unstructured)
   - No way to query average ratings
   - No rating trends over time
   - No rating breakdown by staff member, request type, or time period

3. **Bottleneck Detection**
   - No automatic detection of orders stuck in a status too long
   - No alerts for delayed transitions
   - No SLA tracking per status

4. **Analytics Data Model**
   - No aggregated metrics table
   - No performance KPIs
   - No historical trend data

5. **Dashboard Analytics**
   - No performance charts
   - No bottleneck visualization
   - No rating displays
   - No time-to-completion metrics

---

## 🏗️ Proposed Architecture

### **Option 1: Event Sourcing Pattern (Recommended for Long-term)**

**Concept:**
- Store every status change as an event in a separate `HousekeepingRequestEvent` table
- Reconstruct current state from events
- Enables complete audit trail and time-travel queries

**Pros:**
- Complete audit trail
- Can reconstruct any point in time
- Flexible for future analytics needs
- Industry best practice for audit logging

**Cons:**
- More complex implementation
- Requires event replay for current state
- Higher storage requirements

**Time Estimate:** 4-5 weeks

---

### **Option 2: Status Transition Log Table (Recommended for MVP)**

**Concept:**
- Create `HousekeepingRequestStatusLog` table to track each status change
- Keep current state in `HousekeepingRequest` entity
- Query logs for analytics

**Pros:**
- Simpler implementation
- Fast queries for current state
- Good balance of audit trail and performance
- Easy to understand and maintain

**Cons:**
- Less flexible than event sourcing
- Requires careful log management

**Time Estimate:** 2-3 weeks

---

### **Option 3: Enhanced Entity with Timestamps (Quick Win)**

**Concept:**
- Add timestamp fields directly to `HousekeepingRequest` for each status
- Store rating in separate fields
- Calculate metrics on-the-fly

**Pros:**
- Fastest to implement
- Simple queries
- No additional tables

**Cons:**
- Limited audit trail
- Can't track multiple status changes
- Less flexible for future needs

**Time Estimate:** 1-2 weeks

---

## 🎯 Recommended Approach: Hybrid (Option 2 + Enhanced Entity)

**Phase 1: Status Transition Logging (Week 1-2)**
- Implement `HousekeepingRequestStatusLog` table
- Log every status change with timestamp and user
- Add structured rating fields to `HousekeepingRequest`

**Phase 2: Analytics Service (Week 2-3)**
- Create analytics calculation service
- Build aggregated metrics
- Implement bottleneck detection logic

**Phase 3: Dashboard Integration (Week 3-4)**
- Add analytics widgets to dashboard
- Display performance metrics
- Show bottleneck alerts

---

## 📐 Detailed Design

### **1. Database Schema Changes**

#### **A. New Table: `HousekeepingRequestStatusLog`**

```sql
CREATE TABLE housekeeping.HousekeepingRequestStatusLog (
    Id UUID PRIMARY KEY,
    TenantId UUID NOT NULL,
    HousekeepingRequestId UUID NOT NULL,
    PreviousStatus INT,  -- NULL for initial creation
    NewStatus INT NOT NULL,
    ChangedByUserId UUID NOT NULL,
    ChangedAtUtc TIMESTAMP NOT NULL,
    Notes TEXT,  -- Optional reason for status change
    DurationInPreviousStatusMinutes INT,  -- Calculated duration in previous status
    
    -- Audit fields
    CreatedAt TIMESTAMP NOT NULL,
    CreatedBy UUID NOT NULL,
    
    -- Indexes
    INDEX IX_StatusLog_RequestId (HousekeepingRequestId),
    INDEX IX_StatusLog_TenantId_ChangedAt (TenantId, ChangedAtUtc),
    INDEX IX_StatusLog_Status_ChangedAt (NewStatus, ChangedAtUtc)
);
```

**Purpose:**
- Track every status transition
- Calculate time spent in each status
- Identify bottlenecks
- Audit trail for compliance

---

#### **B. Enhanced `HousekeepingRequest` Entity**

**New Fields to Add:**
```csharp
// Status transition timestamps
public DateTime? AssignedAtUtc { get; set; }        // When moved to Assigned
public DateTime? InProgressAtUtc { get; set; }     // When moved to InProgress
public DateTime? EscalatedAtUtc { get; set; }       // When escalated
public Guid? AssignedByUserId { get; set; }         // Who assigned it
public Guid? StatusChangedByUserId { get; set; }    // Last person to change status

// Rating & Feedback (structured)
public int? Rating { get; set; }                     // 1-5 rating
public string? FeedbackComments { get; set; }       // Separate from Notes
public DateTime? RatedAtUtc { get; set; }           // When rated
public Guid? RatedByUserId { get; set; }           // Who rated (guest)

// Performance metrics (calculated)
public int? TimeToAssignMinutes { get; set; }       // Pending → Assigned
public int? TimeToStartMinutes { get; set; }         // Assigned → InProgress
public int? TimeToCompleteMinutes { get; set; }     // InProgress → Completed
public int? TotalCycleTimeMinutes { get; set; }      // Requested → Completed

// Bottleneck flags
public bool IsStuckInPending { get; set; }          // Stuck > threshold
public bool IsStuckInAssigned { get; set; }         // Stuck > threshold
public bool IsStuckInProgress { get; set; }         // Stuck > threshold
public DateTime? LastStatusChangeUtc { get; set; }  // Last status change time
```

**Purpose:**
- Fast access to current state
- Quick performance queries
- Bottleneck detection flags
- Structured rating storage

---

#### **C. New Table: `HousekeepingRequestAnalytics` (Optional - for aggregated data)**

```sql
CREATE TABLE housekeeping.HousekeepingRequestAnalytics (
    Id UUID PRIMARY KEY,
    TenantId UUID NOT NULL,
    HotelId UUID NOT NULL,
    Date DATE NOT NULL,
    
    -- Request counts
    TotalRequests INT NOT NULL,
    CompletedRequests INT NOT NULL,
    CancelledRequests INT NOT NULL,
    EscalatedRequests INT NOT NULL,
    
    -- Average times (minutes)
    AvgTimeToAssign DECIMAL(10,2),
    AvgTimeToStart DECIMAL(10,2),
    AvgTimeToComplete DECIMAL(10,2),
    AvgTotalCycleTime DECIMAL(10,2),
    
    -- Rating metrics
    AvgRating DECIMAL(3,2),  -- 1.00 to 5.00
    TotalRatings INT,
    RatingDistribution JSONB,  -- {1: 5, 2: 3, 3: 10, 4: 25, 5: 57}
    
    -- Bottleneck metrics
    RequestsStuckInPending INT,
    RequestsStuckInAssigned INT,
    RequestsStuckInProgress INT,
    
    -- Staff performance
    RequestsByStaff JSONB,  -- {staffId: {count, avgTime, avgRating}}
    
    -- Request type breakdown
    RequestsByType JSONB,  -- {Cleaning: {count, avgTime}, Amenity: {count, avgTime}}
    
    CreatedAt TIMESTAMP NOT NULL,
    UpdatedAt TIMESTAMP NOT NULL,
    
    UNIQUE(TenantId, HotelId, Date),
    INDEX IX_Analytics_TenantId_Date (TenantId, Date),
    INDEX IX_Analytics_HotelId_Date (HotelId, Date)
);
```

**Purpose:**
- Pre-aggregated daily metrics
- Fast dashboard queries
- Historical trend analysis
- Reduced query load

---

### **2. Service Layer Changes**

#### **A. Status Transition Service**

**New Service: `IStatusTransitionService`**

**Responsibilities:**
1. Log every status change to `HousekeepingRequestStatusLog`
2. Update `HousekeepingRequest` timestamps
3. Calculate duration metrics
4. Detect bottlenecks
5. Trigger alerts if stuck

**Key Methods:**
```csharp
Task<Result> LogStatusTransitionAsync(
    Guid requestId,
    RequestStatus previousStatus,
    RequestStatus newStatus,
    Guid changedByUserId,
    string? notes = null);

Task<Result<List<StatusTransitionLog>>> GetStatusHistoryAsync(
    Guid requestId);

Task<Result> DetectAndFlagBottlenecksAsync(
    Guid hotelId,
    CancellationToken ct = default);
```

**Bottleneck Detection Logic:**
- **Stuck in Pending**: > 15 minutes (configurable per hotel)
- **Stuck in Assigned**: > 30 minutes (staff accepted but not started)
- **Stuck in Progress**: > EstimatedDurationMinutes + 50% buffer

---

#### **B. Analytics Service**

**New Service: `IHousekeepingAnalyticsService`**

**Responsibilities:**
1. Calculate performance metrics
2. Aggregate daily analytics
3. Generate reports
4. Identify trends

**Key Methods:**
```csharp
Task<Result<RequestPerformanceMetrics>> GetRequestMetricsAsync(
    Guid requestId);

Task<Result<DailyAnalytics>> GetDailyAnalyticsAsync(
    Guid hotelId,
    DateOnly date);

Task<Result<AnalyticsReport>> GetAnalyticsReportAsync(
    Guid hotelId,
    DateOnly fromDate,
    DateOnly toDate);

Task<Result<List<BottleneckAlert>>> GetBottleneckAlertsAsync(
    Guid hotelId);
```

---

#### **C. Enhanced Housekeeping Service**

**Modifications to `IHousekeepingService`:**

1. **UpdateStatusAsync**: Now logs to StatusLog table
2. **AssignStaffAsync**: Logs status transition and calculates TimeToAssign
3. **CompleteRequestAsync**: Logs completion and calculates all metrics
4. **SubmitFeedbackAsync**: Stores rating in structured fields (not Notes)

---

### **3. API Layer Changes**

#### **New Endpoints:**

```csharp
// Analytics endpoints
GET /api/hotels/{hotelId}/housekeeping/admin/analytics/daily?date=2025-01-15
GET /api/hotels/{hotelId}/housekeeping/admin/analytics/report?fromDate=2025-01-01&toDate=2025-01-31
GET /api/hotels/{hotelId}/housekeeping/admin/analytics/bottlenecks
GET /api/hotels/{hotelId}/housekeeping/admin/analytics/performance?staffId={staffId}&fromDate=...&toDate=...

// Request history
GET /api/hotels/{hotelId}/housekeeping/admin/requests/{requestId}/history
GET /api/hotels/{hotelId}/housekeeping/admin/requests/{requestId}/metrics
```

---

### **4. Frontend Dashboard Enhancements**

#### **A. New Analytics Widgets**

**1. Performance Metrics Card**
- Average time to assign
- Average time to start
- Average time to complete
- Total cycle time
- Comparison to previous period

**2. Rating Summary Card**
- Average rating (with trend)
- Rating distribution chart (1-5 stars)
- Rating over time line chart

**3. Bottleneck Alerts Panel**
- List of stuck requests
- Color-coded by severity
- Quick action buttons (escalate, reassign)

**4. Staff Performance Table**
- Staff member name
- Requests completed
- Average completion time
- Average rating received
- Efficiency score

**5. Request Type Breakdown**
- Cleaning vs Amenity requests
- Average time per type
- Volume trends

**6. Time-to-Status Charts**
- Bar chart: Average time in each status
- Line chart: Trend over time
- Heatmap: Performance by day of week / hour

---

#### **B. Enhanced Request Details View**

**New Sections:**
1. **Status History Timeline**
   - Visual timeline of status changes
   - Duration in each status
   - Who changed it and when

2. **Performance Metrics**
   - Time to assign
   - Time to start
   - Time to complete
   - Comparison to average

3. **Rating & Feedback**
   - Star rating display
   - Guest comments
   - Rating date

4. **Bottleneck Indicators**
   - Visual warning if stuck
   - Time since last status change
   - Suggested actions

---

## 🔄 Implementation Phases

### **Phase 1: Foundation (Week 1)**

**Tasks:**
1. Create `HousekeepingRequestStatusLog` entity and migration
2. Add new fields to `HousekeepingRequest` entity
3. Create `StatusTransitionService` interface and implementation
4. Update `HousekeepingService` to log status changes
5. Update `SubmitFeedbackAsync` to use structured rating fields

**Deliverables:**
- Database migration
- Status logging working
- Structured ratings stored

---

### **Phase 2: Metrics Calculation (Week 2)**

**Tasks:**
1. Implement duration calculation logic
2. Create bottleneck detection service
3. Add performance metrics calculation
4. Create background job to detect bottlenecks (optional)
5. Add indexes for performance

**Deliverables:**
- Metrics calculated on status change
- Bottleneck flags set automatically
- Performance queries optimized

---

### **Phase 3: Analytics Service (Week 2-3)**

**Tasks:**
1. Create `HousekeepingAnalyticsService`
2. Implement daily aggregation (optional: use `HousekeepingRequestAnalytics` table)
3. Create analytics DTOs and responses
4. Build analytics API endpoints
5. Add caching for frequently accessed metrics

**Deliverables:**
- Analytics service complete
- API endpoints working
- Daily aggregation running

---

### **Phase 4: Dashboard Integration (Week 3-4)**

**Tasks:**
1. Create analytics NgRx state, actions, effects
2. Build analytics widgets/components
3. Integrate widgets into dashboard
4. Add request details enhancements
5. Implement real-time updates (optional)

**Deliverables:**
- Analytics dashboard live
- Performance metrics visible
- Bottleneck alerts working

---

## 📊 Data Flow Diagram

```
┌─────────────────────────────────────────────────────────────┐
│                    Status Change Event                       │
│  (UpdateStatusAsync, AssignStaffAsync, CompleteRequestAsync) │
└───────────────────────┬─────────────────────────────────────┘
                        │
                        ▼
┌─────────────────────────────────────────────────────────────┐
│            StatusTransitionService                           │
│  1. Log to HousekeepingRequestStatusLog                      │
│  2. Update HousekeepingRequest timestamps                    │
│  3. Calculate duration metrics                               │
│  4. Detect bottlenecks                                       │
│  5. Set bottleneck flags                                     │
└───────────────────────┬─────────────────────────────────────┘
                        │
        ┌───────────────┴───────────────┐
        │                               │
        ▼                               ▼
┌───────────────────────┐   ┌──────────────────────────┐
│  HousekeepingRequest  │   │  StatusLog (Audit Trail)  │
│  (Current State)      │   │  (Historical Events)     │
└───────────────────────┘   └──────────────────────────┘
        │                               │
        └───────────────┬───────────────┘
                        │
                        ▼
┌─────────────────────────────────────────────────────────────┐
│         HousekeepingAnalyticsService                        │
│  - Query StatusLog for metrics                             │
│  - Aggregate daily analytics                                │
│  - Generate reports                                         │
└───────────────────────┬─────────────────────────────────────┘
                        │
                        ▼
┌─────────────────────────────────────────────────────────────┐
│              Analytics API Endpoints                        │
│  GET /analytics/daily                                       │
│  GET /analytics/report                                      │
│  GET /analytics/bottlenecks                                 │
└───────────────────────┬─────────────────────────────────────┘
                        │
                        ▼
┌─────────────────────────────────────────────────────────────┐
│            Frontend Dashboard                               │
│  - Performance Metrics Widgets                              │
│  - Rating Summary                                           │
│  - Bottleneck Alerts                                        │
│  - Staff Performance Table                                  │
└─────────────────────────────────────────────────────────────┘
```

---

## 🎯 Key Metrics to Track

### **1. Time Metrics**
- **Time to Assign**: Pending → Assigned (target: < 5 minutes)
- **Time to Start**: Assigned → InProgress (target: < 15 minutes)
- **Time to Complete**: InProgress → Completed (target: within EstimatedDuration)
- **Total Cycle Time**: Requested → Completed (target: < 2 hours for standard cleaning)

### **2. Rating Metrics**
- **Average Rating**: Overall guest satisfaction (target: > 4.0)
- **Rating Distribution**: Breakdown of 1-5 star ratings
- **Rating Trends**: Rating over time (daily/weekly/monthly)
- **Rating by Staff**: Individual staff performance
- **Rating by Request Type**: Cleaning vs Amenity satisfaction

### **3. Bottleneck Metrics**
- **Stuck in Pending Count**: Requests waiting > 15 minutes
- **Stuck in Assigned Count**: Assigned but not started > 30 minutes
- **Stuck in Progress Count**: In progress > estimated duration + 50%
- **Average Stuck Duration**: How long requests stay stuck

### **4. Volume Metrics**
- **Total Requests**: Daily/weekly/monthly counts
- **Completion Rate**: Completed / Total (target: > 95%)
- **Cancellation Rate**: Cancelled / Total (target: < 5%)
- **Escalation Rate**: Escalated / Total (target: < 2%)

### **5. Staff Performance Metrics**
- **Requests Completed**: Per staff member
- **Average Completion Time**: Per staff member
- **Average Rating**: Per staff member
- **Efficiency Score**: Requests per hour

---

## 🚨 Bottleneck Detection Rules

### **Configuration (per hotel):**
```csharp
public class BottleneckThresholds
{
    public int PendingThresholdMinutes { get; set; } = 15;      // Default: 15 min
    public int AssignedThresholdMinutes { get; set; } = 30;     // Default: 30 min
    public decimal InProgressBufferPercent { get; set; } = 0.5m; // 50% buffer
}
```

### **Detection Logic:**
1. **Stuck in Pending**:
   - Status = Pending
   - Time since RequestedUtc > PendingThresholdMinutes
   - Action: Alert manager, auto-assign if enabled

2. **Stuck in Assigned**:
   - Status = Assigned
   - Time since AssignedAtUtc > AssignedThresholdMinutes
   - Action: Alert staff member, notify supervisor

3. **Stuck in Progress**:
   - Status = InProgress
   - Time since InProgressAtUtc > (EstimatedDurationMinutes * (1 + InProgressBufferPercent))
   - Action: Escalate, check if staff needs help

---

## 📈 Dashboard Visualization Ideas

### **1. Performance Dashboard Tab**

**Layout:**
```
┌─────────────────────────────────────────────────────────────┐
│  Performance Overview                                        │
├─────────────────────────────────────────────────────────────┤
│  [Avg Time to Assign: 4.2 min] [Avg Time to Start: 12 min]  │
│  [Avg Time to Complete: 28 min] [Total Cycle: 45 min]       │
└─────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────┐
│  Rating Summary                                              │
├─────────────────────────────────────────────────────────────┤
│  ⭐⭐⭐⭐⭐ 4.3/5.0 (127 ratings)                            │
│  [Bar Chart: Rating Distribution]                           │
│  [Line Chart: Rating Trend (Last 30 days)]                   │
└─────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────┐
│  Bottleneck Alerts (3)                                      │
├─────────────────────────────────────────────────────────────┤
│  🔴 Room 205 - Stuck in Pending (18 min) [Escalate]         │
│  🟡 Room 312 - Stuck in Assigned (35 min) [Reassign]       │
│  🟡 Room 108 - Stuck in Progress (65 min) [Check]          │
└─────────────────────────────────────────────────────────────┘
```

### **2. Staff Performance Tab**

**Layout:**
```
┌─────────────────────────────────────────────────────────────┐
│  Staff Performance                                           │
├─────────────────────────────────────────────────────────────┤
│  [Table: Staff | Requests | Avg Time | Avg Rating | Score]  │
│  John Doe    | 45 | 25 min | 4.5 ⭐ | 92%                    │
│  Jane Smith  | 38 | 28 min | 4.2 ⭐ | 85%                    │
│  ...                                                          │
└─────────────────────────────────────────────────────────────┘
```

### **3. Request Details Enhancement**

**New Sections:**
- **Status Timeline**: Visual timeline with durations
- **Performance Metrics**: Comparison to averages
- **Rating Display**: Star rating with comments
- **Bottleneck Indicator**: Warning if stuck

---

## 🔧 Technical Considerations

### **1. Performance Optimization**

**Indexes:**
- `IX_StatusLog_RequestId` - Fast history lookup
- `IX_StatusLog_TenantId_ChangedAt` - Fast analytics queries
- `IX_StatusLog_Status_ChangedAt` - Fast bottleneck detection

**Caching:**
- Cache daily analytics for 5 minutes
- Cache staff performance for 10 minutes
- Invalidate on status change

**Query Optimization:**
- Use materialized views for complex aggregations (PostgreSQL)
- Batch bottleneck detection (run every 5 minutes)
- Use read replicas for analytics queries

---

### **2. Data Retention**

**Status Logs:**
- Keep detailed logs for 90 days
- Archive older logs to cold storage
- Aggregate older data into daily summaries

**Analytics:**
- Keep daily aggregates indefinitely
- Keep detailed metrics for 1 year
- Archive older data monthly

---

### **3. Real-time Updates**

**Options:**
1. **Polling**: Dashboard polls every 30 seconds
2. **WebSocket**: Real-time updates on status changes
3. **SignalR**: Push notifications for bottlenecks

**Recommendation**: Start with polling, upgrade to WebSocket later

---

## 📝 Migration Strategy

### **Step 1: Add New Fields (Non-Breaking)**
- Add new nullable fields to `HousekeepingRequest`
- Create `HousekeepingRequestStatusLog` table
- Deploy migration

### **Step 2: Backfill Historical Data (Optional)**
- Create migration script to backfill status logs from existing requests
- Calculate initial metrics for existing completed requests
- Run during low-traffic period

### **Step 3: Enable Logging**
- Deploy service changes
- Start logging new status changes
- Monitor performance

### **Step 4: Enable Analytics**
- Deploy analytics service
- Start calculating metrics
- Monitor query performance

### **Step 5: Enable Dashboard**
- Deploy frontend changes
- Enable analytics widgets
- Gather user feedback

---

## 🎯 Success Criteria

### **Functional Requirements:**
- ✅ Every status change is logged with timestamp and user
- ✅ Performance metrics calculated automatically
- ✅ Bottlenecks detected and flagged
- ✅ Ratings stored in structured format
- ✅ Analytics dashboard displays all metrics
- ✅ Request details show status history

### **Performance Requirements:**
- ✅ Status logging adds < 50ms to status change operations
- ✅ Analytics queries complete in < 2 seconds
- ✅ Dashboard loads in < 3 seconds
- ✅ Real-time updates refresh within 30 seconds

### **Business Requirements:**
- ✅ Hotel admins can see average completion times
- ✅ Hotel admins can identify stuck requests
- ✅ Hotel admins can view staff performance
- ✅ Hotel admins can analyze rating trends
- ✅ Hotel admins can export analytics reports

---

## 🚀 Future Enhancements (Post-MVP)

1. **Predictive Analytics**
   - Forecast request volume
   - Predict completion times
   - Staff workload optimization

2. **Advanced Reporting**
   - Custom report builder
   - Scheduled email reports
   - PDF export with charts

3. **Machine Learning**
   - Anomaly detection
   - Optimal staff assignment
   - Dynamic duration estimation

4. **Integration**
   - Export to BI tools (Power BI, Tableau)
   - API for third-party analytics
   - Webhook notifications for bottlenecks

---

## 📚 References

- Current Housekeeping Module: `src/RoomixOS.Domain/Housekeeping/`
- Current Service: `src/RoomixOS.Application/Housekeeping/Services/HousekeepingService.cs`
- Current Dashboard: `src/RoomixOS.Web/src/app/features/housekeeping/components/dashboard/`
- Similar Pattern: Restaurant order status tracking (for reference)

---

## ✅ Next Steps

1. **Review & Approve**: Review this plan with stakeholders
2. **Prioritize**: Decide which phases to implement first
3. **Design Review**: Technical design review session
4. **Create Tasks**: Break down into development tasks
5. **Start Implementation**: Begin Phase 1

---

**Document Version:** 1.0  
**Last Updated:** 2025-01-15  
**Author:** AI Assistant  
**Status:** Ready for Review

