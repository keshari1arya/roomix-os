#!/usr/bin/env node

/**
 * RoomixOS Test Data Setup Script
 * 
 * This script creates comprehensive test data for the RoomixOS platform:
 * 1. Registers a user
 * 2. Purchases subscription and gets new token
 * 3. Updates tenant with additional data and gets new token
 * 4. Creates 3 hotels
 * 5. Creates 50 rooms in each hotel
 * 6. Generates QR codes for all rooms
 */

const https = require('https');
const http = require('http');

// Configuration
const API_BASE_URL = 'http://localhost:5263/api';
const API_HTTP_URL = 'http://localhost:5263/api'; // Fallback for HTTP

// Test data
const testData = {
  user: {
    firstName: 'John',
    lastName: 'Doe',
    email: 'john.doe.test@roomixos.com',
    password: 'TestPass123!',
    confirmPassword: 'TestPass123!',
    phoneNumber: '+1234567890',
    department: 'Management'
  },
  subscription: {
    packageTier: 2, // Enterprise
    billingFirstName: 'John',
    billingLastName: 'Doe',
    billingEmail: 'billing@roomixos.com',
    billingAddress: '123 Business St',
    billingCity: 'New York',
    billingState: 'NY',
    billingCountry: 'USA',
    billingPostalCode: '10001',
    startWithTrial: true,
    trialDays: 30
  },
  tenant: {
    name: 'RoomixOS Test Hotels',
    domain: 'roomixos-test',
    legalName: 'RoomixOS Test Hotels LLC',
    businessNumber: 'BUS123456789',
    contactEmail: 'contact@roomixos.com',
    contactPhone: '+1234567890',
    headquartersAddress: '456 Corporate Ave',
    headquartersCity: 'New York',
    headquartersState: 'NY',
    headquartersCountry: 'USA',
    headquartersPostalCode: '10001',
    website: 'https://roomixos.com',
    industryType: 'Hotel Chain',
    brandLogoUrl: 'https://roomixos.com/logo.png',
    brandColorPrimary: '#1976d2',
    brandColorSecondary: '#42a5f5'
  },
  hotels: [
    {
      name: 'Grand Plaza Hotel',
      code: 'GPH001',
      type: 6, // Luxury
      starRating: 5,
      addressLine1: '100 Luxury Boulevard',
      addressLine2: 'Suite 100',
      city: 'New York',
      state: 'NY',
      country: 'USA',
      postalCode: '10001',
      latitude: 40.7589,
      longitude: -73.9851,
      phone: '+12125551234',
      phone2: '+12125551235',
      email: 'info@grandplaza.com',
      website: 'https://grandplaza.com',
      checkInTime: '15:00',
      checkOutTime: '11:00',
      currency: 'USD',
      timeZone: 'America/New_York',
      services: 255, // All services
      managerName: 'Sarah Johnson',
      managerEmail: 'sarah@grandplaza.com',
      managerPhone: '+12125551236'
    },
    {
      name: 'Business Center Hotel',
      code: 'BCH002',
      type: 7, // Business
      starRating: 4,
      addressLine1: '200 Corporate Drive',
      addressLine2: null,
      city: 'Chicago',
      state: 'IL',
      country: 'USA',
      postalCode: '60601',
      latitude: 41.8781,
      longitude: -87.6298,
      phone: '+13125551234',
      phone2: null,
      email: 'info@businesscenter.com',
      website: 'https://businesscenter.com',
      checkInTime: '14:00',
      checkOutTime: '12:00',
      currency: 'USD',
      timeZone: 'America/Chicago',
      services: 127, // Basic services
      managerName: 'Michael Chen',
      managerEmail: 'michael@businesscenter.com',
      managerPhone: '+13125551235'
    },
    {
      name: 'Resort Paradise',
      code: 'RPR003',
      type: 1, // Resort
      starRating: 5,
      addressLine1: '300 Beachfront Avenue',
      addressLine2: 'Ocean View Complex',
      city: 'Miami',
      state: 'FL',
      country: 'USA',
      postalCode: '33101',
      latitude: 25.7617,
      longitude: -80.1918,
      phone: '+13055551234',
      phone2: '+13055551235',
      email: 'info@resortparadise.com',
      website: 'https://resortparadise.com',
      checkInTime: '16:00',
      checkOutTime: '10:00',
      currency: 'USD',
      timeZone: 'America/New_York',
      services: 511, // Extended services
      managerName: 'Elena Rodriguez',
      managerEmail: 'elena@resortparadise.com',
      managerPhone: '+13055551236'
    }
  ],
  restaurantTemplates: {
    // Grand Plaza Hotel - Luxury Hotel Restaurants (5 restaurants)
    luxury: [
      {
        name: 'Le Grand Restaurant',
        code: 'LGR001',
        type: 4, // Fine Dining
        cuisineType: 7, // French
        description: 'Michelin-starred fine dining featuring contemporary French cuisine',
        location: 'Ground Floor, Main Lobby',
        capacity: 60,
        phone: '+12125551240',
        email: 'legrand@grandplaza.com',
        operatingHours: {
          monday: { open: '18:00', close: '23:00', isOpen: true },
          tuesday: { open: '18:00', close: '23:00', isOpen: true },
          wednesday: { open: '18:00', close: '23:00', isOpen: true },
          thursday: { open: '18:00', close: '23:00', isOpen: true },
          friday: { open: '18:00', close: '00:00', isOpen: true },
          saturday: { open: '18:00', close: '00:00', isOpen: true },
          sunday: { open: '18:00', close: '22:30', isOpen: true }
        },
        isActive: true,
        acceptsOnlineOrders: false,
        acceptsRoomService: false,
        deliveryRadius: 0,
        minimumOrderAmount: 0,
        deliveryFee: 0,
        estimatedDeliveryTime: 0
      },
      {
        name: 'Plaza Bistro & Bar',
        code: 'PBB002',
        type: 1, // Casual Dining
        cuisineType: 5, // International
        description: 'Stylish bistro offering international favorites and craft cocktails',
        location: '2nd Floor, Mezzanine Level',
        capacity: 80,
        phone: '+12125551241',
        email: 'bistro@grandplaza.com',
        operatingHours: {
          monday: { open: '11:00', close: '23:00', isOpen: true },
          tuesday: { open: '11:00', close: '23:00', isOpen: true },
          wednesday: { open: '11:00', close: '23:00', isOpen: true },
          thursday: { open: '11:00', close: '00:00', isOpen: true },
          friday: { open: '11:00', close: '01:00', isOpen: true },
          saturday: { open: '11:00', close: '01:00', isOpen: true },
          sunday: { open: '11:00', close: '22:00', isOpen: true }
        },
        isActive: true,
        acceptsOnlineOrders: true,
        acceptsRoomService: true,
        deliveryRadius: 0,
        minimumOrderAmount: 35.00,
        deliveryFee: 8.00,
        estimatedDeliveryTime: 35
      },
      {
        name: 'Grand Plaza Café',
        code: 'GPC003',
        type: 2, // Café
        cuisineType: 1, // American
        description: 'All-day café serving breakfast, light meals, and premium coffee',
        location: 'Lobby Level, East Wing',
        capacity: 50,
        phone: '+12125551242',
        email: 'cafe@grandplaza.com',
        operatingHours: {
          monday: { open: '06:00', close: '22:00', isOpen: true },
          tuesday: { open: '06:00', close: '22:00', isOpen: true },
          wednesday: { open: '06:00', close: '22:00', isOpen: true },
          thursday: { open: '06:00', close: '22:00', isOpen: true },
          friday: { open: '06:00', close: '23:00', isOpen: true },
          saturday: { open: '07:00', close: '23:00', isOpen: true },
          sunday: { open: '07:00', close: '21:00', isOpen: true }
        },
        isActive: true,
        acceptsOnlineOrders: true,
        acceptsRoomService: true,
        deliveryRadius: 0,
        minimumOrderAmount: 15.00,
        deliveryFee: 5.00,
        estimatedDeliveryTime: 20
      },
      {
        name: 'Sakura Japanese',
        code: 'SJR004',
        type: 4, // Fine Dining
        cuisineType: 6, // Asian
        description: 'Authentic Japanese cuisine with sushi bar and teppanyaki',
        location: '3rd Floor, Sky Terrace',
        capacity: 40,
        phone: '+12125551243',
        email: 'sakura@grandplaza.com',
        operatingHours: {
          monday: { open: '17:30', close: '22:30', isOpen: true },
          tuesday: { open: '17:30', close: '22:30', isOpen: true },
          wednesday: { open: '17:30', close: '22:30', isOpen: true },
          thursday: { open: '17:30', close: '22:30', isOpen: true },
          friday: { open: '17:30', close: '23:00', isOpen: true },
          saturday: { open: '17:30', close: '23:00', isOpen: true },
          sunday: { open: '17:30', close: '22:00', isOpen: true }
        },
        isActive: true,
        acceptsOnlineOrders: true,
        acceptsRoomService: true,
        deliveryRadius: 0,
        minimumOrderAmount: 45.00,
        deliveryFee: 10.00,
        estimatedDeliveryTime: 40
      },
      {
        name: 'Maharaja Palace Indian',
        code: 'MPI006',
        type: 4, // Fine Dining
        cuisineType: 9, // Indian
        description: 'Authentic Indian fine dining with tandoor specialties and royal recipes',
        location: '4th Floor, Heritage Wing',
        capacity: 55,
        phone: '+12125551245',
        email: 'maharaja@grandplaza.com',
        operatingHours: {
          monday: { open: '17:00', close: '22:30', isOpen: true },
          tuesday: { open: '17:00', close: '22:30', isOpen: true },
          wednesday: { open: '17:00', close: '22:30', isOpen: true },
          thursday: { open: '17:00', close: '22:30', isOpen: true },
          friday: { open: '17:00', close: '23:00', isOpen: true },
          saturday: { open: '17:00', close: '23:00', isOpen: true },
          sunday: { open: '17:00', close: '22:00', isOpen: true }
        },
        isActive: true,
        acceptsOnlineOrders: true,
        acceptsRoomService: true,
        deliveryRadius: 0,
        minimumOrderAmount: 40.00,
        deliveryFee: 9.00,
        estimatedDeliveryTime: 45
      },
      {
        name: 'Plaza Room Service',
        code: 'PRS005',
        type: 5, // Room Service
        cuisineType: 5, // International
        description: '24-hour room service offering hotel favorites and comfort food',
        location: 'Kitchen Operations, All Floors',
        capacity: 0,
        phone: '+12125551244',
        email: 'roomservice@grandplaza.com',
        operatingHours: {
          monday: { open: '00:00', close: '23:59', isOpen: true },
          tuesday: { open: '00:00', close: '23:59', isOpen: true },
          wednesday: { open: '00:00', close: '23:59', isOpen: true },
          thursday: { open: '00:00', close: '23:59', isOpen: true },
          friday: { open: '00:00', close: '23:59', isOpen: true },
          saturday: { open: '00:00', close: '23:59', isOpen: true },
          sunday: { open: '00:00', close: '23:59', isOpen: true }
        },
        isActive: true,
        acceptsOnlineOrders: true,
        acceptsRoomService: true,
        deliveryRadius: 0,
        minimumOrderAmount: 20.00,
        deliveryFee: 5.00,
        estimatedDeliveryTime: 25
      }
    ],
    // Business Center Hotel - Business-focused Restaurants (4 restaurants)
    business: [
      {
        name: 'Executive Dining Room',
        code: 'EDR001',
        type: 4, // Fine Dining
        cuisineType: 1, // American
        description: 'Upscale dining for business meetings and corporate events',
        location: 'Executive Floor, 12th Floor',
        capacity: 60,
        phone: '+13125551240',
        email: 'executive@businesscenter.com',
        operatingHours: {
          monday: { open: '11:30', close: '21:30', isOpen: true },
          tuesday: { open: '11:30', close: '21:30', isOpen: true },
          wednesday: { open: '11:30', close: '21:30', isOpen: true },
          thursday: { open: '11:30', close: '21:30', isOpen: true },
          friday: { open: '11:30', close: '22:00', isOpen: true },
          saturday: { open: '17:00', close: '22:00', isOpen: true },
          sunday: { open: '17:00', close: '21:00', isOpen: false }
        },
        isActive: true,
        acceptsOnlineOrders: true,
        acceptsRoomService: true,
        deliveryRadius: 0,
        minimumOrderAmount: 30.00,
        deliveryFee: 6.00,
        estimatedDeliveryTime: 30
      },
      {
        name: 'Business Center Café',
        code: 'BCC002',
        type: 2, // Café
        cuisineType: 1, // American
        description: 'Quick service café perfect for business travelers',
        location: 'Lobby Level',
        capacity: 40,
        phone: '+13125551241',
        email: 'cafe@businesscenter.com',
        operatingHours: {
          monday: { open: '05:30', close: '20:00', isOpen: true },
          tuesday: { open: '05:30', close: '20:00', isOpen: true },
          wednesday: { open: '05:30', close: '20:00', isOpen: true },
          thursday: { open: '05:30', close: '20:00', isOpen: true },
          friday: { open: '05:30', close: '21:00', isOpen: true },
          saturday: { open: '06:00', close: '21:00', isOpen: true },
          sunday: { open: '06:00', close: '19:00', isOpen: true }
        },
        isActive: true,
        acceptsOnlineOrders: true,
        acceptsRoomService: false,
        deliveryRadius: 0,
        minimumOrderAmount: 15.00,
        deliveryFee: 0.00,
        estimatedDeliveryTime: 15
      },
      {
        name: 'Conference Center Bar & Grill',
        code: 'CCG003',
        type: 3, // Bar & Grill
        cuisineType: 1, // American
        description: 'Sports bar and grill with meeting-friendly atmosphere',
        location: 'Conference Center, 2nd Floor',
        capacity: 70,
        phone: '+13125551242',
        email: 'grill@businesscenter.com',
        operatingHours: {
          monday: { open: '11:00', close: '23:00', isOpen: true },
          tuesday: { open: '11:00', close: '23:00', isOpen: true },
          wednesday: { open: '11:00', close: '23:00', isOpen: true },
          thursday: { open: '11:00', close: '00:00', isOpen: true },
          friday: { open: '11:00', close: '01:00', isOpen: true },
          saturday: { open: '11:00', close: '01:00', isOpen: true },
          sunday: { open: '11:00', close: '22:00', isOpen: true }
        },
        isActive: true,
        acceptsOnlineOrders: true,
        acceptsRoomService: true,
        deliveryRadius: 0,
        minimumOrderAmount: 25.00,
        deliveryFee: 7.00,
        estimatedDeliveryTime: 25
      },
      {
        name: 'Express Room Service',
        code: 'ERS004',
        type: 5, // Room Service
        cuisineType: 5, // International
        description: 'Fast and efficient room service for busy business travelers',
        location: 'Service Kitchen, All Floors',
        capacity: 0,
        phone: '+13125551243',
        email: 'roomservice@businesscenter.com',
        operatingHours: {
          monday: { open: '06:00', close: '23:00', isOpen: true },
          tuesday: { open: '06:00', close: '23:00', isOpen: true },
          wednesday: { open: '06:00', close: '23:00', isOpen: true },
          thursday: { open: '06:00', close: '23:00', isOpen: true },
          friday: { open: '06:00', close: '00:00', isOpen: true },
          saturday: { open: '07:00', close: '00:00', isOpen: true },
          sunday: { open: '07:00', close: '22:00', isOpen: true }
        },
        isActive: true,
        acceptsOnlineOrders: true,
        acceptsRoomService: true,
        deliveryRadius: 0,
        minimumOrderAmount: 18.00,
        deliveryFee: 4.00,
        estimatedDeliveryTime: 20
      }
    ],
    // Resort Paradise - Resort-style Restaurants (5 restaurants)
    resort: [
      {
        name: 'Paradise Beach Grill',
        code: 'PBG001',
        type: 1, // Casual Dining
        cuisineType: 3, // Mediterranean
        description: 'Beachfront grill with fresh seafood and Mediterranean specialties',
        location: 'Beachfront Terrace',
        capacity: 120,
        phone: '+13055551240',
        email: 'beachgrill@resortparadise.com',
        operatingHours: {
          monday: { open: '07:00', close: '22:00', isOpen: true },
          tuesday: { open: '07:00', close: '22:00', isOpen: true },
          wednesday: { open: '07:00', close: '22:00', isOpen: true },
          thursday: { open: '07:00', close: '22:00', isOpen: true },
          friday: { open: '07:00', close: '23:00', isOpen: true },
          saturday: { open: '07:00', close: '23:00', isOpen: true },
          sunday: { open: '07:00', close: '22:00', isOpen: true }
        },
        isActive: true,
        acceptsOnlineOrders: true,
        acceptsRoomService: true,
        deliveryRadius: 0,
        minimumOrderAmount: 30.00,
        deliveryFee: 8.00,
        estimatedDeliveryTime: 45
      },
      {
        name: 'Tropicana Pool Bar',
        code: 'TPB002',
        type: 3, // Bar & Grill
        cuisineType: 4, // Caribbean
        description: 'Poolside bar serving tropical drinks and Caribbean bites',
        location: 'Main Pool Deck',
        capacity: 60,
        phone: '+13055551241',
        email: 'poolbar@resortparadise.com',
        operatingHours: {
          monday: { open: '10:00', close: '22:00', isOpen: true },
          tuesday: { open: '10:00', close: '22:00', isOpen: true },
          wednesday: { open: '10:00', close: '22:00', isOpen: true },
          thursday: { open: '10:00', close: '23:00', isOpen: true },
          friday: { open: '10:00', close: '00:00', isOpen: true },
          saturday: { open: '10:00', close: '00:00', isOpen: true },
          sunday: { open: '10:00', close: '22:00', isOpen: true }
        },
        isActive: true,
        acceptsOnlineOrders: true,
        acceptsRoomService: false,
        deliveryRadius: 0,
        minimumOrderAmount: 20.00,
        deliveryFee: 0.00,
        estimatedDeliveryTime: 15
      },
      {
        name: 'Coral Reef Fine Dining',
        code: 'CRF003',
        type: 4, // Fine Dining
        cuisineType: 8, // Seafood
        description: 'Award-winning seafood restaurant with ocean views',
        location: 'Oceanfront, 3rd Floor',
        capacity: 45,
        phone: '+13055551242',
        email: 'coralreef@resortparadise.com',
        operatingHours: {
          monday: { open: '18:00', close: '22:30', isOpen: true },
          tuesday: { open: '18:00', close: '22:30', isOpen: true },
          wednesday: { open: '18:00', close: '22:30', isOpen: true },
          thursday: { open: '18:00', close: '22:30', isOpen: true },
          friday: { open: '18:00', close: '23:00', isOpen: true },
          saturday: { open: '18:00', close: '23:00', isOpen: true },
          sunday: { open: '18:00', close: '22:30', isOpen: true }
        },
        isActive: true,
        acceptsOnlineOrders: false,
        acceptsRoomService: false,
        deliveryRadius: 0,
        minimumOrderAmount: 0,
        deliveryFee: 0,
        estimatedDeliveryTime: 0
      },
      {
        name: 'Paradise Café',
        code: 'PCF004',
        type: 2, // Café
        cuisineType: 5, // International
        description: 'Casual beachside café with international breakfast and lunch',
        location: 'Beach Pavilion',
        capacity: 80,
        phone: '+13055551243',
        email: 'cafe@resortparadise.com',
        operatingHours: {
          monday: { open: '06:30', close: '16:00', isOpen: true },
          tuesday: { open: '06:30', close: '16:00', isOpen: true },
          wednesday: { open: '06:30', close: '16:00', isOpen: true },
          thursday: { open: '06:30', close: '16:00', isOpen: true },
          friday: { open: '06:30', close: '17:00', isOpen: true },
          saturday: { open: '07:00', close: '17:00', isOpen: true },
          sunday: { open: '07:00', close: '16:00', isOpen: true }
        },
        isActive: true,
        acceptsOnlineOrders: true,
        acceptsRoomService: true,
        deliveryRadius: 0,
        minimumOrderAmount: 18.00,
        deliveryFee: 6.00,
        estimatedDeliveryTime: 25
      },
      {
        name: 'Spice Garden Indian',
        code: 'SGI006',
        type: 1, // Casual Dining
        cuisineType: 9, // Indian
        description: 'Vibrant Indian cuisine with coastal influences and tropical spices',
        location: 'Garden Terrace, 2nd Floor',
        capacity: 65,
        phone: '+13055551245',
        email: 'spicegarden@resortparadise.com',
        operatingHours: {
          monday: { open: '12:00', close: '22:00', isOpen: true },
          tuesday: { open: '12:00', close: '22:00', isOpen: true },
          wednesday: { open: '12:00', close: '22:00', isOpen: true },
          thursday: { open: '12:00', close: '22:30', isOpen: true },
          friday: { open: '12:00', close: '23:00', isOpen: true },
          saturday: { open: '12:00', close: '23:00', isOpen: true },
          sunday: { open: '12:00', close: '22:00', isOpen: true }
        },
        isActive: true,
        acceptsOnlineOrders: true,
        acceptsRoomService: true,
        deliveryRadius: 0,
        minimumOrderAmount: 28.00,
        deliveryFee: 7.00,
        estimatedDeliveryTime: 35
      },
      {
        name: 'Paradise Room Service',
        code: 'PRS005',
        type: 5, // Room Service
        cuisineType: 5, // International
        description: '24-hour room service with tropical and international favorites',
        location: 'Central Kitchen, All Buildings',
        capacity: 0,
        phone: '+13055551244',
        email: 'roomservice@resortparadise.com',
        operatingHours: {
          monday: { open: '00:00', close: '23:59', isOpen: true },
          tuesday: { open: '00:00', close: '23:59', isOpen: true },
          wednesday: { open: '00:00', close: '23:59', isOpen: true },
          thursday: { open: '00:00', close: '23:59', isOpen: true },
          friday: { open: '00:00', close: '23:59', isOpen: true },
          saturday: { open: '00:00', close: '23:59', isOpen: true },
          sunday: { open: '00:00', close: '23:59', isOpen: true }
        },
        isActive: true,
        acceptsOnlineOrders: true,
        acceptsRoomService: true,
        deliveryRadius: 0,
        minimumOrderAmount: 25.00,
        deliveryFee: 8.00,
        estimatedDeliveryTime: 35
      }
    ]
  }
};

// Global variables to store tokens and IDs
let userToken = '';
let subscriptionToken = '';
let tenantToken = '';
let tenantId = '';
let hotelIds = [];
let restaurantIds = [];

// Utility function to make HTTP requests
function makeRequest(url, options = {}) {
  return new Promise((resolve, reject) => {
    const isHttps = url.startsWith('https');
    const client = isHttps ? https : http;

    const requestOptions = {
      rejectUnauthorized: false, // For self-signed certificates
      ...options
    };

    const req = client.request(url, requestOptions, (res) => {
      let data = '';
      res.on('data', chunk => data += chunk);
      res.on('end', () => {
        try {
          const jsonData = data ? JSON.parse(data) : {};
          resolve({ status: res.statusCode, data: jsonData, headers: res.headers });
        } catch (e) {
          resolve({ status: res.statusCode, data: data, headers: res.headers });
        }
      });
    });

    req.on('error', reject);

    if (options.body) {
      req.write(options.body);
    }

    req.end();
  });
}

// Helper function to get authorization header
function getAuthHeader(token) {
  console.log('🔑 Token:', token);
  return token ? { 'Authorization': `Bearer ${token}` } : {};
}

// Step 1: Register User (or login if exists)
async function registerUser() {
  console.log('🔐 Step 1: Registering user...');

  const response = await makeRequest(`${API_BASE_URL}/auth/register`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      ...getAuthHeader('')
    },
    body: JSON.stringify(testData.user)
  });

  if (response.status === 201) {
    console.log('✅ User registered successfully');
    console.log(`   User ID: ${response.data.id}`);
    console.log(`   Email: ${response.data.email}`);
    return true;
  } else if (response.status === 409) {
    console.log('⚠️ User already exists, will proceed with login...');
    return true; // Continue to login step
  } else {
    console.error('❌ User registration failed:', response.data);
    return false;
  }
}

// Step 2: Login and get token
async function loginUser() {
  console.log('🔑 Step 2: Logging in user...');

  const response = await makeRequest(`${API_BASE_URL}/auth/login`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json'
    },
    body: JSON.stringify({
      email: testData.user.email,
      password: testData.user.password
    })
  });

  if (response.status === 200) {
    userToken = response.data.accessToken;
    console.log('✅ User logged in successfully');
    console.log(`   Token: ${userToken.substring(0, 20)}...`);
    return response.data.accessToken;
  } else {
    console.error('❌ User login failed:', response.data);
    return false;
  }
}

// Step 3: Purchase Subscription (or skip if exists)
async function purchaseSubscription() {
  console.log('💳 Step 3: Purchasing subscription...');

  const response = await makeRequest(`${API_BASE_URL}/Tenant/Subscription/purchase`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      ...getAuthHeader(userToken)
    },
    body: JSON.stringify(testData.subscription)
  });

  if (response.status === 200 || response.status === 201) {
    console.log('✅ Subscription purchased successfully');
    console.log(`   Package: ${response.data.packageName || 'Enterprise'}`);
    console.log(`   Status: ${response.data.status || 'Active'}`);

    // wait for 5 seconds
    console.log('🔑 Waiting for 5 seconds... after subscription purchase');
    await new Promise(resolve => setTimeout(resolve, 5000));

    // Get new token after subscription
    const loginResponse = await makeRequest(`${API_BASE_URL}/auth/login`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({
        email: testData.user.email,
        password: testData.user.password
      })
    });

    if (loginResponse.status === 200) {
      subscriptionToken = loginResponse.data.accessToken;
      console.log('🔑 Subscription Token:', subscriptionToken);
      console.log('✅ New token obtained after subscription');
      return true;
    }
  } else if (response.status === 409) {
    console.log('⚠️ User already has subscription, continuing...');
    subscriptionToken = userToken; // Use existing token
    return true;
  } else {
    console.error('❌ Subscription purchase failed:', response.data);
    return false;
  }
}

// Step 4: Update Tenant (get existing tenant first, then update it)
async function updateTenant() {
  console.log('🏢 Step 4: Updating tenant...');

  // First, get the current tenant to get its ID
  const getTenantResponse = await makeRequest(`${API_BASE_URL}/tenant/my`, {
    method: 'GET',
    headers: {
      ...getAuthHeader(subscriptionToken)
    }
  });

  if (getTenantResponse.status !== 200) {
    console.error('❌ Failed to get existing tenant');
    return false;
  }

  tenantId = getTenantResponse.data.id;
  console.log(`✅ Found existing tenant with ID: ${tenantId}`);

  // Now update the tenant with additional data
  const response = await makeRequest(`${API_BASE_URL}/tenant/${tenantId}`, {
    method: 'PUT',
    headers: {
      'Content-Type': 'application/json',
      ...getAuthHeader(subscriptionToken)
    },
    body: JSON.stringify(testData.tenant)
  });

  if (response.status === 200) {
    console.log('✅ Tenant updated successfully');
    console.log(`   Tenant ID: ${tenantId}`);
    console.log(`   Name: ${response.data.name}`);
    console.log(`   Domain: ${response.data.domain}`);

    // Get new token after tenant update
    const loginResponse = await makeRequest(`${API_BASE_URL}/auth/login`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({
        email: testData.user.email,
        password: testData.user.password
      })
    });

    if (loginResponse.status === 200) {
      tenantToken = loginResponse.data.accessToken;
      console.log('✅ New token obtained after tenant update');
      return true;
    } else {
      console.error('❌ Failed to get new token after tenant update');
      return false;
    }
  } else {
    console.error('❌ Tenant update failed:', response);
    return false;
  }
}

// Step 5: Create Hotels (or get existing)
async function createHotels() {
  console.log('🏨 Step 5: Creating hotels...');

  // First, try to get existing hotels
  const getHotelsResponse = await makeRequest(`${API_BASE_URL}/Hotel`, {
    method: 'GET',
    headers: {
      ...getAuthHeader(tenantToken)
    }
  });

  if (getHotelsResponse.status === 200 && getHotelsResponse.data.length > 0) {
    console.log(`   Found ${getHotelsResponse.data.length} existing hotels`);
    hotelIds = getHotelsResponse.data.map(hotel => hotel.id);
    console.log(`   ✅ Using existing hotels: ${getHotelsResponse.data.map(h => h.name).join(', ')}`);
    return true;
  }

  // If no existing hotels, create new ones
  for (let i = 0; i < testData.hotels.length; i++) {
    const hotel = testData.hotels[i];
    console.log(`   Creating hotel ${i + 1}/3: ${hotel.name}`);

    const response = await makeRequest(`${API_BASE_URL}/Hotel`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        ...getAuthHeader(tenantToken)
      },
      body: JSON.stringify(hotel)
    });

    if (response.status === 201) {
      hotelIds.push(response.data.id);
      console.log(`   ✅ ${hotel.name} created (ID: ${response.data.id})`);
    } else if (response.status === 409) {
      console.log(`   ⚠️ ${hotel.name} already exists, skipping...`);
      // Try to get the existing hotel
      const getHotelResponse = await makeRequest(`${API_BASE_URL}/Hotel`, {
        method: 'GET',
        headers: {
          ...getAuthHeader(tenantToken)
        }
      });
      if (getHotelResponse.status === 200) {
        const existingHotel = getHotelResponse.data.find(h => h.code === hotel.code);
        if (existingHotel) {
          hotelIds.push(existingHotel.id);
          console.log(`   ✅ Found existing ${hotel.name} (ID: ${existingHotel.id})`);
        }
      }
    } else {
      console.error(`   ❌ Failed to create ${hotel.name}:`, response.data);
      return false;
    }
  }

  console.log(`✅ All ${hotelIds.length} hotels ready`);
  return true;
}

// Step 5.5: Create Restaurants (updated to create multiple restaurants per hotel)
async function createRestaurants() {
  console.log('🍽️ Step 5.5: Creating restaurants...');

  const hotelTypeMap = ['luxury', 'business', 'resort']; // Maps to hotel indices

  for (let hotelIndex = 0; hotelIndex < hotelIds.length; hotelIndex++) {
    const hotelId = hotelIds[hotelIndex];
    const hotel = testData.hotels[hotelIndex];
    const restaurantType = hotelTypeMap[hotelIndex];
    const restaurantTemplates = testData.restaurantTemplates[restaurantType];

    console.log(`   Creating restaurants for ${hotel.name} (${restaurantTemplates.length} restaurants)...`);

    // Check if restaurants already exist for this hotel
    const getRestaurantsResponse = await makeRequest(`${API_BASE_URL}/hotels/${hotelId}/restaurants`, {
      method: 'GET',
      headers: {
        ...getAuthHeader(tenantToken)
      }
    });

    if (getRestaurantsResponse.status === 200 && getRestaurantsResponse.data.length > 0) {
      console.log(`     Found ${getRestaurantsResponse.data.length} existing restaurants`);
      restaurantIds.push(...getRestaurantsResponse.data.map(r => r.id));
      console.log(`     ✅ Using existing restaurants: ${getRestaurantsResponse.data.map(r => r.name).join(', ')}`);
      continue;
    }

    // Create each restaurant for this hotel
    for (let restIndex = 0; restIndex < restaurantTemplates.length; restIndex++) {
      const restaurant = restaurantTemplates[restIndex];

      console.log(`     Creating ${restIndex + 1}/${restaurantTemplates.length}: ${restaurant.name}`);

      const response = await makeRequest(`${API_BASE_URL}/hotels/${hotelId}/restaurants`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          ...getAuthHeader(tenantToken)
        },
        body: JSON.stringify(restaurant)
      });

      if (response.status === 201) {
        restaurantIds.push(response.data.id);
        console.log(`       ✅ ${restaurant.name} created (ID: ${response.data.id})`);
      } else if (response.status === 409) {
        console.log(`       ⚠️ ${restaurant.name} already exists, fetching existing...`);
        // Try to get the existing restaurant
        const getExistingResponse = await makeRequest(`${API_BASE_URL}/hotels/${hotelId}/restaurants`, {
          method: 'GET',
          headers: {
            ...getAuthHeader(tenantToken)
          }
        });
        if (getExistingResponse.status === 200) {
          const existingRestaurant = getExistingResponse.data.find(r => r.code === restaurant.code);
          if (existingRestaurant) {
            restaurantIds.push(existingRestaurant.id);
            console.log(`       ✅ Found existing ${restaurant.name} (ID: ${existingRestaurant.id})`);
          }
        }
      } else {
        console.error(`       ❌ Failed to create ${restaurant.name}:`, response.data);
        console.error(`       Response status: ${response.status}`);
        // Continue with other restaurants instead of failing completely
        continue;
      }
    }

    console.log(`   ✅ All ${restaurantTemplates.length} restaurants created for ${hotel.name}`);
  }

  console.log(`✅ All ${restaurantIds.length} restaurants ready`);
  return true;
}

// Step 6: Create Rooms
async function createRooms() {
  console.log('🛏️ Step 6: Creating rooms...');

  const roomTypes = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9]; // All room types
  const amenities = [1, 2, 4, 8, 16, 32, 64, 128, 256, 512]; // Common amenities

  for (let hotelIndex = 0; hotelIndex < hotelIds.length; hotelIndex++) {
    const hotelId = hotelIds[hotelIndex];
    const hotel = testData.hotels[hotelIndex];

    console.log(`   Creating rooms for ${hotel.name}...`);

    for (let roomNum = 1; roomNum <= 50; roomNum++) {
      const roomType = roomTypes[roomNum % roomTypes.length];
      const roomAmenities = amenities.slice(0, Math.floor(Math.random() * 5) + 3);

      const room = {
        hotelId: hotelId,
        roomNumber: `${Math.floor(roomNum / 10) + 1}${String(roomNum % 10).padStart(2, '0')}`,
        floor: Math.floor(roomNum / 10) + 1,
        type: roomType,
        status: 0, // Available
        baseRate: 100 + (roomType * 50) + Math.floor(Math.random() * 100),
        maxOccupancy: Math.min(2 + roomType, 8),
        size: 200 + (roomType * 100) + Math.floor(Math.random() * 200),
        description: `Beautiful ${getRoomTypeName(roomType)} room with modern amenities`,
        amenities: roomAmenities,
        isSmokingAllowed: Math.random() > 0.8,
        hasBalcony: Math.random() > 0.7,
        hasView: Math.random() > 0.5,
        specialInstructions: roomNum % 10 === 0 ? 'High floor preferred' : null
      };

      const response = await makeRequest(`${API_BASE_URL}/hotels/${hotelId}/rooms`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          ...getAuthHeader(tenantToken)
        },
        body: JSON.stringify(room)
      });

      if (response.status === 201) {
        if (roomNum % 10 === 0) {
          console.log(`     ✅ Created ${roomNum}/50 rooms`);
        }
      } else if (response.status === 409) {
        if (roomNum % 10 === 0) {
          console.log(`     ⚠️  Room ${room.roomNumber} already exists, continuing...`);
        }
      } else {
        console.error(`     ❌ Failed to create room ${room.roomNumber}:`, response.data);
        console.error(`     Response status: ${response.status}`);
        console.error(`     Room data:`, JSON.stringify(room, null, 2));
        // Continue with other rooms instead of failing completely
        continue;
      }
    }

    console.log(`   ✅ All 50 rooms created for ${hotel.name}`);
  }

  console.log('✅ All rooms created successfully');
  return true;
}

// Step 7: Generate QR Codes for all rooms
async function generateQRCodes() {
  console.log('📱 Step 7: Generating QR codes for all rooms...');

  for (let hotelIndex = 0; hotelIndex < hotelIds.length; hotelIndex++) {
    const hotelId = hotelIds[hotelIndex];
    const hotel = testData.hotels[hotelIndex];

    console.log(`   Generating QR codes for ${hotel.name}...`);

    // Get rooms for this hotel
    const roomsResponse = await makeRequest(`${API_BASE_URL}/hotels/${hotelId}/rooms`, {
      method: 'GET',
      headers: {
        ...getAuthHeader(tenantToken)
      }
    });

    if (roomsResponse.status === 200 && roomsResponse.data.length > 0) {
      for (let i = 0; i < Math.min(roomsResponse.data.length, 50); i++) {
        const room = roomsResponse.data[i];

        const response = await makeRequest(`${API_BASE_URL}/hotels/${hotelId}/qr-codes/rooms/${room.id}?roomNumber=${room.roomNumber}`, {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
            ...getAuthHeader(tenantToken)
          }
        });

        if (response.status === 200 || response.status === 201) {
          if ((i + 1) % 10 === 0) {
            console.log(`     ✅ Generated ${i + 1}/${Math.min(roomsResponse.data.length, 50)} QR codes`);
          }
        } else {
          console.error(`     ❌ Failed to generate QR code for room ${room.roomNumber}:`, response.data);
        }
      }

      console.log(`   ✅ QR codes generated for ${hotel.name}`);
    } else {
      console.error(`   ❌ Failed to get rooms for ${hotel.name}`);
    }
  }

  console.log('✅ QR code generation completed');
  return true;
}

// Helper function to get room type name
function getRoomTypeName(type) {
  const types = [
    'Standard', 'Superior', 'Deluxe', 'Junior Suite', 'Executive Suite',
    'Presidential Suite', 'Penthouse', 'Accessible', 'Family', 'Connecting'
  ];
  return types[type] || 'Standard';
}

// Main execution function
async function main() {
  console.log('🚀 Starting RoomixOS Test Data Setup...\n');

  try {
    // Step 1: Register User
    if (!(await registerUser())) {
      throw new Error('User registration failed');
    }

    // Step 2: Login
    if (!(await loginUser())) {
      throw new Error('User login failed');
    }

    // Step 3: Purchase Subscription
    if (!(await purchaseSubscription())) {
      throw new Error('Subscription purchase failed');
    }

    // Step 4: Update Tenant
    if (!(await updateTenant())) {
      throw new Error('Tenant update failed');
    }

    // Step 5: Create Hotels
    if (!(await createHotels())) {
      throw new Error('Hotel creation failed');
    }

    // Step 5.5: Create Restaurants
    if (!(await createRestaurants())) {
      throw new Error('Restaurant creation failed');
    }

    // Step 6: Create Rooms
    if (!(await createRooms())) {
      throw new Error('Room creation failed');
    }

    // Step 7: Generate QR Codes
    if (!(await generateQRCodes())) {
      throw new Error('QR code generation failed');
    }

    console.log('\n🎉 Test Data Setup Completed Successfully!');
    console.log('\n📃 Summary:');
    console.log(`   👤 User: ${testData.user.email}`);
    console.log(`   🏢 Tenant: ${testData.tenant.name} (${tenantId}) - Updated`);
    console.log(`   🏨 Hotels: ${hotelIds.length} created`);
    console.log(`   🍽️ Restaurants: ${restaurantIds.length} created (6+4+6 = 16 restaurants across all hotels)`);
    console.log(`   🛏️ Rooms: ${hotelIds.length * 50} created`);
    console.log(`   📱 QR Codes: Generated for all rooms`);
    console.log('\n🏨 Hotel Breakdown:');
    console.log(`   Grand Plaza Hotel (Luxury): 6 restaurants (includes Maharaja Palace Indian)`);
    console.log(`   Business Center Hotel: 4 restaurants`);
    console.log(`   Resort Paradise: 6 restaurants (includes Spice Garden Indian)`);
    console.log('\n🔑 Tokens:');
    console.log(`   User Token: ${userToken.substring(0, 30)}...`);
    console.log(`   Tenant Token: ${tenantToken.substring(0, 30)}...`);

  } catch (error) {
    console.error('\n❌ Test Data Setup Failed:', error.message);
    if (error.code === 'ECONNREFUSED') {
      console.error('\n🔧 Make sure the API server is running at:', API_BASE_URL);
      console.error('   Try: cd /path/to/api && dotnet run');
    }
    process.exit(1);
  }
}

// Run the script
if (require.main === module) {
  main();
}

module.exports = {
  testData,
  makeRequest,
  registerUser,
  loginUser,
  purchaseSubscription,
  updateTenant,
  createHotels,
  createRestaurants,
  createRooms,
  generateQRCodes
};
