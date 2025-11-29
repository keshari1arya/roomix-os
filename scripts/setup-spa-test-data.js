#!/usr/bin/env node

/**
 * RoomixOS Spa Test Data Setup
 * - Logs in with the same test user used in setup-test-data.js
 * - For each existing hotel, creates spa treatments, therapists, and rooms
 * - Creates comprehensive spa data including treatments, variants, therapists, and rooms
 * - Total: 3 hotels × 8 treatments × 3 variants × 4 therapists × 6 rooms = comprehensive spa setup
 */

const https = require('https');
const http = require('http');
const fs = require('fs');
const path = require('path');

const API_BASE_URL = 'http://localhost:5263/api';

const testUser = {
  email: 'john.doe.test@roomixos.com',
  password: 'TestPass123!'
};

// Spa treatment data structures
const SPA_TREATMENTS = {
    'massage': {
        name: 'Massage Therapy',
        basePrice: 120,
        baseDuration: 60,
        treatments: [
            {
                name: 'Swedish Massage',
                description: 'Classic relaxation massage using long strokes, kneading, and circular movements',
                durationMinutes: 60,
                basePrice: 120,
                treatmentType: 0, // Massage
                variants: [
                    { name: 'Standard', durationMinutes: 60, variantPrice: 120, isDefault: true },
                    { name: 'Extended', durationMinutes: 90, variantPrice: 160, isDefault: false },
                    { name: 'Express', durationMinutes: 30, variantPrice: 80, isDefault: false }
                ]
            },
            {
                name: 'Deep Tissue Massage',
                description: 'Intensive massage targeting deeper layers of muscle and connective tissue',
                durationMinutes: 75,
                basePrice: 150,
                treatmentType: 0, // Massage
                variants: [
                    { name: 'Standard', durationMinutes: 75, variantPrice: 150, isDefault: true },
                    { name: 'Extended', durationMinutes: 90, variantPrice: 180, isDefault: false },
                    { name: 'Intensive', durationMinutes: 120, variantPrice: 220, isDefault: false }
                ]
            },
            {
                name: 'Hot Stone Massage',
                description: 'Therapeutic massage using heated stones to relax muscles and improve circulation',
                durationMinutes: 90,
                basePrice: 180,
                treatmentType: 0, // Massage
                variants: [
                    { name: 'Standard', durationMinutes: 90, variantPrice: 180, isDefault: true },
                    { name: 'Extended', durationMinutes: 120, variantPrice: 220, isDefault: false }
                ]
            }
        ]
    },
    'facial': {
        name: 'Facial Treatments',
        basePrice: 100,
        baseDuration: 60,
        treatments: [
            {
                name: 'Classic Facial',
                description: 'Deep cleansing facial with exfoliation, extraction, and hydrating mask',
                durationMinutes: 60,
                basePrice: 100,
                treatmentType: 1, // Facial
                variants: [
                    { name: 'Standard', durationMinutes: 60, variantPrice: 100, isDefault: true },
                    { name: 'Deluxe', durationMinutes: 90, variantPrice: 140, isDefault: false }
                ]
            },
            {
                name: 'Anti-Aging Facial',
                description: 'Advanced facial treatment targeting fine lines and age spots',
                durationMinutes: 90,
                basePrice: 160,
                treatmentType: 1, // Facial
                variants: [
                    { name: 'Standard', durationMinutes: 90, variantPrice: 160, isDefault: true },
                    { name: 'Premium', durationMinutes: 120, variantPrice: 200, isDefault: false }
                ]
            },
            {
                name: 'HydraFacial',
                description: 'Medical-grade resurfacing treatment for immediate skin improvement',
                durationMinutes: 60,
                basePrice: 200,
                treatmentType: 1, // Facial
                variants: [
                    { name: 'Standard', durationMinutes: 60, variantPrice: 200, isDefault: true }
                ]
            }
        ]
    },
    'body': {
        name: 'Body Treatments',
        basePrice: 140,
        baseDuration: 75,
        treatments: [
            {
                name: 'Body Wrap',
                description: 'Detoxifying body wrap with seaweed and essential oils',
                durationMinutes: 90,
                basePrice: 140,
                treatmentType: 2, // BodyWrap
                variants: [
                    { name: 'Standard', durationMinutes: 90, variantPrice: 140, isDefault: true },
                    { name: 'Deluxe', durationMinutes: 120, variantPrice: 180, isDefault: false }
                ]
            },
            {
                name: 'Salt Scrub',
                description: 'Exfoliating salt scrub to remove dead skin and improve circulation',
                durationMinutes: 60,
                basePrice: 120,
                treatmentType: 2, // BodyWrap
                variants: [
                    { name: 'Standard', durationMinutes: 60, variantPrice: 120, isDefault: true },
                    { name: 'Extended', durationMinutes: 75, variantPrice: 140, isDefault: false }
                ]
            }
        ]
    },
    'nail': {
        name: 'Nail Services',
        basePrice: 60,
        baseDuration: 45,
        treatments: [
            {
                name: 'Manicure',
                description: 'Classic manicure with nail shaping, cuticle care, and polish',
                durationMinutes: 45,
                basePrice: 60,
                treatmentType: 3, // Manicure
                variants: [
                    { name: 'Classic', durationMinutes: 45, variantPrice: 60, isDefault: true },
                    { name: 'Deluxe', durationMinutes: 60, variantPrice: 80, isDefault: false }
                ]
            },
            {
                name: 'Pedicure',
                description: 'Relaxing pedicure with foot soak, exfoliation, and nail care',
                durationMinutes: 60,
                basePrice: 80,
                treatmentType: 4, // Pedicure
                variants: [
                    { name: 'Classic', durationMinutes: 60, variantPrice: 80, isDefault: true },
                    { name: 'Deluxe', durationMinutes: 75, variantPrice: 100, isDefault: false }
                ]
            }
        ]
    },
    'wellness': {
        name: 'Wellness Services',
        basePrice: 100,
        baseDuration: 60,
        treatments: [
            {
                name: 'Sauna Session',
                description: 'Traditional Finnish sauna experience for detoxification and relaxation',
                durationMinutes: 30,
                basePrice: 50,
                treatmentType: 5, // Sauna
                variants: [
                    { name: 'Standard', durationMinutes: 30, variantPrice: 50, isDefault: true },
                    { name: 'Extended', durationMinutes: 45, variantPrice: 70, isDefault: false }
                ]
            },
            {
                name: 'Steam Room',
                description: 'Aromatic steam room session with essential oils for respiratory wellness',
                durationMinutes: 30,
                basePrice: 40,
                treatmentType: 6, // Steam
                variants: [
                    { name: 'Standard', durationMinutes: 30, variantPrice: 40, isDefault: true }
                ]
            }
        ]
    }
};

// Therapist data
const THERAPISTS = [
    {
        firstName: 'Sarah',
        lastName: 'Johnson',
        email: 'sarah.johnson@spa.com',
        bio: 'Licensed massage therapist with 8 years of experience in Swedish, deep tissue, and hot stone massage',
        specializations: [0, 2, 3], // MassageTherapy, Reflexology, Aromatherapy
        gender: 1 // Female
    },
    {
        firstName: 'Michael',
        lastName: 'Chen',
        email: 'michael.chen@spa.com',
        bio: 'Certified esthetician specializing in advanced facial treatments and anti-aging therapies',
        specializations: [1, 3], // Skincare, Aromatherapy
        gender: 0 // Male
    },
    {
        firstName: 'Elena',
        lastName: 'Rodriguez',
        email: 'elena.rodriguez@spa.com',
        bio: 'Master nail technician with expertise in luxury manicures and pedicures',
        specializations: [5], // NailCare
        gender: 1 // Female
    },
    {
        firstName: 'David',
        lastName: 'Thompson',
        email: 'david.thompson@spa.com',
        bio: 'Wellness specialist with certifications in body treatments and holistic therapies',
        specializations: [0, 2, 4], // MassageTherapy, Reflexology, SportsTherapy
        gender: 0 // Male
    }
];

// Treatment room data
const TREATMENT_ROOMS = [
    {
        name: 'Serenity Suite',
        location: '2nd Floor, East Wing',
        capacity: 1,
        description: 'Private suite with ocean view, perfect for couples treatments'
    },
    {
        name: 'Zen Room',
        location: '3rd Floor, Spa Level',
        capacity: 1,
        description: 'Tranquil room with natural lighting and calming decor'
    },
    {
        name: 'Harmony Room',
        location: '3rd Floor, Spa Level',
        capacity: 1,
        description: 'Spacious room with heated floors and aromatherapy diffuser'
    },
    {
        name: 'Wellness Studio',
        location: '4th Floor, Wellness Center',
        capacity: 2,
        description: 'Large studio for group treatments and wellness classes'
    },
    {
        name: 'Reflection Room',
        location: '2nd Floor, West Wing',
        capacity: 1,
        description: 'Intimate room with fireplace and meditation space'
    },
    {
        name: 'Tranquility Suite',
        location: '3rd Floor, Spa Level',
        capacity: 1,
        description: 'Premium suite with private changing area and relaxation lounge'
    }
];

function makeRequest(url, options = {}) {
    return new Promise((resolve, reject) => {
        const isHttps = url.startsWith('https');
        const client = isHttps ? https : http;

        const requestOptions = {
            rejectUnauthorized: false,
            ...options
        };

        const req = client.request(url, requestOptions, (res) => {
            let data = '';
            res.on('data', (chunk) => (data += chunk));
            res.on('end', () => {
                try {
                    const jsonData = data ? JSON.parse(data) : {};
                    resolve({ status: res.statusCode, data: jsonData, headers: res.headers });
                } catch (_) {
                    resolve({ status: res.statusCode, data, headers: res.headers });
                }
            });
        });

        req.on('error', reject);
        if (options.body) req.write(options.body);
        req.end();
    });
}

function authHeader(token) {
    return token ? { Authorization: `Bearer ${token}` } : {};
}

async function login() {
    const res = await makeRequest(`${API_BASE_URL}/auth/login`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(testUser)
    });
    if (res.status !== 200) throw new Error(`Login failed: ${res.status}`);
    return res.data.accessToken;
}

async function getHotels(token) {
    const res = await makeRequest(`${API_BASE_URL}/Hotel`, {
        method: 'GET',
        headers: { ...authHeader(token) }
    });
    if (res.status !== 200) throw new Error(`Get hotels failed: ${res.status}`);
    return res.data;
}

// Create spa treatment
async function createTreatment(token, hotelId, treatmentData) {
    const res = await makeRequest(`${API_BASE_URL}/spa/admin/treatments`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', ...authHeader(token) },
        body: JSON.stringify({
            hotelId: hotelId,
            name: treatmentData.name,
            description: treatmentData.description,
            durationMinutes: treatmentData.durationMinutes,
            basePrice: treatmentData.basePrice,
            currencyCode: 'USD',
            treatmentType: treatmentData.treatmentType,
            isActive: true
        })
    });
    if (res.status !== 201 && res.status !== 200) throw new Error(`Create treatment failed: ${res.status} ${JSON.stringify(res.data)}`);
    return res.data;
}

// Create treatment variant
async function createTreatmentVariant(token, treatmentId, variantData) {
    const res = await makeRequest(`${API_BASE_URL}/spa/admin/treatments/${treatmentId}/variants`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', ...authHeader(token) },
        body: JSON.stringify({
            name: variantData.name,
            durationMinutes: variantData.durationMinutes,
            variantPrice: variantData.variantPrice,
            isDefault: variantData.isDefault
        })
    });
    if (res.status !== 201 && res.status !== 200) throw new Error(`Create variant failed: ${res.status} ${JSON.stringify(res.data)}`);
    return res.data;
}

// Create therapist
async function createTherapist(token, hotelId, therapistData) {
    const res = await makeRequest(`${API_BASE_URL}/spa/admin/therapists`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', ...authHeader(token) },
        body: JSON.stringify({
            hotelId: hotelId,
            firstName: therapistData.firstName,
            lastName: therapistData.lastName,
            email: therapistData.email,
            bio: therapistData.bio,
            specializations: therapistData.specializations,
            gender: therapistData.gender,
            isActive: true
        })
    });
    if (res.status !== 201 && res.status !== 200) throw new Error(`Create therapist failed: ${res.status} ${JSON.stringify(res.data)}`);
    return res.data;
}

// Create treatment room
async function createTreatmentRoom(token, hotelId, roomData) {
    const res = await makeRequest(`${API_BASE_URL}/spa/admin/rooms`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', ...authHeader(token) },
        body: JSON.stringify({
            hotelId: hotelId,
            name: roomData.name,
            location: roomData.location,
            capacity: roomData.capacity,
            isActive: true
        })
    });
    if (res.status !== 201 && res.status !== 200) throw new Error(`Create room failed: ${res.status} ${JSON.stringify(res.data)}`);
    return res.data;
}

async function seedForHotel(token, hotel) {
    console.log(`\n🧘‍♀️ Seeding spa data for hotel: ${hotel.name} (${hotel.id})`);

    // Create treatments and variants
    const treatmentIds = [];
    for (const category of Object.values(SPA_TREATMENTS)) {
        for (const treatment of category.treatments) {
            console.log(`  Creating treatment: ${treatment.name}`);

            const createdTreatment = await createTreatment(token, hotel.id, treatment);
            treatmentIds.push(createdTreatment.id);
            console.log(`    ✅ Treatment created: ${createdTreatment.name} (${createdTreatment.id})`);

            // Create variants for this treatment
            for (const variant of treatment.variants) {
                await createTreatmentVariant(token, createdTreatment.id, variant);
                console.log(`      ✅ Variant created: ${variant.name} (${variant.durationMinutes}min - $${variant.variantPrice})`);
            }
        }
    }

    // Create therapists
    const therapistIds = [];
    for (const therapist of THERAPISTS) {
        console.log(`  Creating therapist: ${therapist.firstName} ${therapist.lastName}`);

        const createdTherapist = await createTherapist(token, hotel.id, therapist);
        therapistIds.push(createdTherapist.id);
        console.log(`    ✅ Therapist created: ${therapist.firstName} ${therapist.lastName} (${createdTherapist.id})`);
    }

    // Create treatment rooms
    const roomIds = [];
    for (const room of TREATMENT_ROOMS) {
        console.log(`  Creating room: ${room.name}`);

        const createdRoom = await createTreatmentRoom(token, hotel.id, room);
        roomIds.push(createdRoom.id);
        console.log(`    ✅ Room created: ${room.name} (${createdRoom.id})`);
    }

    console.log(`  ✅ Spa data created for ${hotel.name}:`);
    console.log(`    - Treatments: ${treatmentIds.length}`);
    console.log(`    - Therapists: ${therapistIds.length}`);
    console.log(`    - Rooms: ${roomIds.length}`);
}

async function main() {
    console.log('🚀 Seeding Spa test data...');
    try {
        const token = await login();
        const hotels = await getHotels(token);
        if (!hotels || hotels.length === 0) throw new Error('No hotels found');

        for (const hotel of hotels) {
            await seedForHotel(token, hotel);
        }

        // Calculate and display totals
        const totalHotels = hotels.length;
        const totalTreatments = Object.values(SPA_TREATMENTS).reduce((sum, category) => sum + category.treatments.length, 0);
        const totalVariants = Object.values(SPA_TREATMENTS).reduce((sum, category) =>
            sum + category.treatments.reduce((tSum, treatment) => tSum + treatment.variants.length, 0), 0);
        const totalTherapists = THERAPISTS.length;
        const totalRooms = TREATMENT_ROOMS.length;

        console.log('\n🎉 Spa test data seeded successfully');
        console.log('\n📈 Seeding Summary:');
        console.log(`   🏨 Hotels processed: ${totalHotels}`);
        console.log(`   🧘‍♀️ Treatments per hotel: ${totalTreatments}`);
        console.log(`   🔄 Variants per hotel: ${totalVariants}`);
        console.log(`   👨‍⚕️ Therapists per hotel: ${totalTherapists}`);
        console.log(`   🏠 Rooms per hotel: ${totalRooms}`);
        console.log(`   📊 Total treatments: ${totalHotels * totalTreatments}`);
        console.log(`   📊 Total variants: ${totalHotels * totalVariants}`);
        console.log(`   📊 Total therapists: ${totalHotels * totalTherapists}`);
        console.log(`   📊 Total rooms: ${totalHotels * totalRooms}`);

        console.log('\n🧘‍♀️ Treatment Categories:');
        Object.entries(SPA_TREATMENTS).forEach(([key, category]) => {
            console.log(`   ${category.name}: ${category.treatments.length} treatments`);
        });

        console.log('\n👨‍⚕️ Therapist Specializations:');
        THERAPISTS.forEach(therapist => {
            const specNames = therapist.specializations.map(s =>
                ['Massage Therapy', 'Skincare', 'Reflexology', 'Aromatherapy', 'Sports Therapy', 'Nail Care', 'General'][s] || 'Unknown'
            );
            console.log(`   ${therapist.firstName} ${therapist.lastName}: ${specNames.join(', ')}`);
        });

    } catch (err) {
        console.error('❌ Failed to seed spa data:', err.message);
        if (err.code === 'ECONNREFUSED') {
            console.error('\n🔧 Make sure the API server is running at:', API_BASE_URL);
            console.error('   Try: cd /path/to/api && dotnet run');
        }
        process.exit(1);
    }
}

if (require.main === module) {
    main();
}
