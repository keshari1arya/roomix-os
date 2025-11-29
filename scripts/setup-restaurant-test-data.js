// #!/usr/bin/env node

/**
 * RoomixOS Restaurant Test Data Setup
 * - Logs in with the same test user used in setup-test-data.js
 * - For each existing hotel, gets existing restaurants (now 3-5 restaurants per hotel)
 * - For each restaurant, creates 5 menus
 * - For each menu, creates 3 categories and 30 items
 * - Total: 14 restaurants × 5 menus × 3 categories × 30 items = 6,300 items
 */

const https = require('https');
const http = require('http');

const API_BASE_URL = 'http://localhost:5263/api';

const testUser = {
  email: 'john.doe.test@roomixos.com',
  password: 'TestPass123!'
};

// Restaurant cuisine data structures
const RESTAURANT_CUISINES = {
  'fine_dining': {
    name: 'Fine Dining',
    priceMultiplier: 2.5,
    menus: {
      0: { name: 'Morning Elegance', desc: 'Sophisticated breakfast selections with artisanal ingredients' },
      1: { name: 'Midday Refinement', desc: 'Curated lunch experience featuring seasonal ingredients' },
      2: { name: 'Evening Indulgence', desc: 'Multi-course dinner tasting menu with wine pairings' },
      3: { name: 'Chef\'s Selection', desc: 'All-day signature dishes from our executive chef' },
      4: { name: 'Private Dining Service', desc: 'Exclusive in-room fine dining experience' }
    },
    categories: ['Amuse-Bouche', 'Signature Entrees', 'Artisan Desserts'],
    menuItems: {
      // Breakfast items - elegant morning selections
      0: {
        'Amuse-Bouche': [
          { name: 'Smoked Salmon Canape', desc: 'Norwegian smoked salmon on brioche with dill crème fraîche', ingredients: 'Smoked salmon, brioche, crème fraîche, dill, capers' },
          { name: 'Quail Egg Benedict', desc: 'Delicate quail eggs on toasted brioche with hollandaise', ingredients: 'Quail eggs, brioche, hollandaise sauce, chives, truffle oil' },
          { name: 'Avocado Sphere', desc: 'Molecular avocado sphere with lime and sea salt', ingredients: 'Avocado, lime, agar, sea salt, microgreens' }
        ],
        'Signature Entrees': [
          { name: 'Lobster Benedict Royale', desc: 'Poached eggs on lobster cake with champagne hollandaise', ingredients: 'Lobster, poached eggs, english muffin, champagne hollandaise, caviar' },
          { name: 'Wagyu Beef Hash', desc: 'Premium wagyu beef hash with truffle and farm eggs', ingredients: 'Wagyu beef, fingerling potatoes, truffle, farm eggs, herbs' },
          { name: 'Duck Confit Omelet', desc: 'Three-egg omelet with duck confit and aged gruyere', ingredients: 'Duck confit, farm eggs, gruyere cheese, chives, butter' }
        ],
        'Artisan Desserts': [
          { name: 'French Toast Soufflé', desc: 'Brioche soufflé with vanilla bean and berry compote', ingredients: 'Brioche, vanilla bean, mixed berries, maple syrup, butter' },
          { name: 'Chocolate Croissant Bread Pudding', desc: 'Warm bread pudding made with pain au chocolat', ingredients: 'Pain au chocolat, custard, dark chocolate, vanilla ice cream' }
        ]
      },
      // Lunch items - refined midday selections
      1: {
        'Amuse-Bouche': [
          { name: 'Tuna Tartare Spoon', desc: 'Yellowfin tuna tartare with wasabi and sesame', ingredients: 'Yellowfin tuna, wasabi, sesame, soy sauce, cucumber' },
          { name: 'Foie Gras Macaron', desc: 'Sweet and savory macaron filled with foie gras mousse', ingredients: 'Foie gras, macaron shells, port wine reduction, pistachios' }
        ],
        'Signature Entrees': [
          { name: 'Pan-Seared Halibut', desc: 'Wild halibut with cauliflower purée and caviar beurre blanc', ingredients: 'Wild halibut, cauliflower, caviar, white wine, butter, leeks' },
          { name: 'Duck Breast aux Cerises', desc: 'Duck breast with cherry gastrique and potato fondant', ingredients: 'Duck breast, cherry gastrique, fingerling potatoes, garlic, thyme' },
          { name: 'Bouillabaisse Marseillaise', desc: 'Traditional French fish stew with rouille and croutons', ingredients: 'Mixed fish, saffron, tomatoes, fennel, rouille, croutons' }
        ],
        'Artisan Desserts': [
          { name: 'Lemon Tart Moderne', desc: 'Deconstructed lemon tart with meringue and berry coulis', ingredients: 'Lemon curd, meringue, shortbread, berry coulis, edible flowers' },
          { name: 'Chocolate Opera Cake', desc: 'Layered almond sponge with chocolate ganache', ingredients: 'Almond sponge, chocolate ganache, gold leaf, raspberry' }
        ]
      },
      // Dinner items - sophisticated evening cuisine
      2: {
        'Amuse-Bouche': [
          { name: 'Caviar Pearls on Blinis', desc: 'Ossetra caviar with crème fraîche on buckwheat blinis', ingredients: 'Ossetra caviar, buckwheat blinis, crème fraîche, chives, lemon zest' },
          { name: 'Oyster Pearl Shooters', desc: 'Fresh oyster with cucumber and champagne foam', ingredients: 'Blue point oysters, cucumber, champagne, dill, pink peppercorns' },
          { name: 'Truffle Oil Pearls', desc: 'Molecular gastronomy spheres bursting with truffle essence', ingredients: 'Black truffle oil, agar, parmesan, micro herbs' }
        ],
        'Signature Entrees': [
          { name: 'Wagyu Beef Tenderloin', desc: 'Grade A5 Wagyu with roasted bone marrow and red wine jus', ingredients: 'A5 Wagyu beef, bone marrow, red wine, shallots, thyme, seasonal vegetables' },
          { name: 'Lobster Thermidor Supreme', desc: 'Maine lobster in cognac-infused cream sauce with gruyere', ingredients: 'Maine lobster, cognac, heavy cream, gruyere cheese, mustard, paprika' },
          { name: 'Rack of Lamb Provençal', desc: 'Herb-crusted lamb with ratatouille and lavender jus', ingredients: 'Rack of lamb, herbes de Provence, ratatouille, lavender, red wine' }
        ],
        'Artisan Desserts': [
          { name: 'Chocolate Soufflé Royale', desc: 'Valrhona chocolate soufflé with gold leaf and raspberry coulis', ingredients: 'Valrhona chocolate, eggs, raspberry coulis, gold leaf, vanilla bean' },
          { name: 'Crème Brûlée Trinity', desc: 'Trio of vanilla, lavender, and orange blossom crème brûlée', ingredients: 'Heavy cream, vanilla beans, lavender, orange blossom, raw sugar' },
          { name: 'Tarte Tatin Deconstructed', desc: 'Modern interpretation with caramelized apples and cinnamon ice cream', ingredients: 'Honeycrisp apples, puff pastry, caramel, cinnamon ice cream, candied walnuts' }
        ]
      },
      // All Day items - versatile selections
      3: {
        'Amuse-Bouche': [
          { name: 'Cheese Soufflé Bites', desc: 'Mini gruyere soufflés with herb oil', ingredients: 'Gruyere cheese, eggs, flour, herbs, truffle oil' },
          { name: 'Beef Tartare Canapé', desc: 'Hand-cut beef tartare on toasted baguette', ingredients: 'Beef tenderloin, capers, shallots, egg yolk, mustard, baguette' }
        ],
        'Signature Entrees': [
          { name: 'Coq au Vin Moderne', desc: 'Free-range chicken braised in burgundy wine', ingredients: 'Free-range chicken, burgundy wine, pearl onions, mushrooms, bacon' },
          { name: 'Sea Bass en Croûte', desc: 'Mediterranean sea bass in herb pastry crust', ingredients: 'Sea bass, puff pastry, herbs, lemon, olive tapenade' }
        ],
        'Artisan Desserts': [
          { name: 'Profiteroles au Chocolat', desc: 'Choux pastry filled with vanilla cream and chocolate sauce', ingredients: 'Choux pastry, vanilla pastry cream, dark chocolate sauce, almonds' },
          { name: 'Mille-feuille aux Fraises', desc: 'Layered pastry with strawberries and vanilla cream', ingredients: 'Puff pastry, strawberries, vanilla cream, powdered sugar' }
        ]
      },
      // Room Service items - elegant comfort food
      4: {
        'Amuse-Bouche': [
          { name: 'Soup Shooter Trio', desc: 'Three elegant soup shooters with garnishes', ingredients: 'Butternut squash, tomato bisque, mushroom, cream, herbs' }
        ],
        'Signature Entrees': [
          { name: 'Beef Bourguignon', desc: 'Classic braised beef in red wine with vegetables', ingredients: 'Beef chuck, red wine, carrots, pearl onions, mushrooms, herbs' },
          { name: 'Salmon Wellington', desc: 'Atlantic salmon wrapped in puff pastry with dill', ingredients: 'Atlantic salmon, puff pastry, spinach, dill, lemon' }
        ],
        'Artisan Desserts': [
          { name: 'Chocolate Lava Cake', desc: 'Warm chocolate cake with molten center and vanilla ice cream', ingredients: 'Dark chocolate, butter, eggs, vanilla ice cream, berry coulis' }
        ]
      }
    }
  },
  'italian': {
    name: 'Italian',
    priceMultiplier: 1.5,
    menus: {
      0: { name: 'Colazione Italiana', desc: 'Traditional Italian breakfast with fresh pastries and espresso' },
      1: { name: 'Pranzo della Nonna', desc: 'Grandmother\'s lunch recipes passed down through generations' },
      2: { name: 'Cena Romantica', desc: 'Romantic dinner featuring authentic regional Italian dishes' },
      3: { name: 'Tutto il Giorno', desc: 'All-day favorites from across Italy\'s diverse regions' },
      4: { name: 'Servizio in Camera', desc: 'Italian comfort food delivered to your room' }
    },
    categories: ['Antipasti', 'Primi Piatti', 'Dolci'],
    menuItems: {
      // Breakfast items - Italian morning favorites
      0: {
        'Antipasti': [
          { name: 'Cornetto e Cappuccino', desc: 'Fresh croissant with house cappuccino', ingredients: 'Italian cornetto, espresso, steamed milk, sugar' },
          { name: 'Bruschetta Mattutina', desc: 'Morning bruschetta with tomato and fresh basil', ingredients: 'Rustic bread, San Marzano tomatoes, basil, olive oil, garlic' }
        ],
        'Primi Piatti': [
          { name: 'Frittata alle Erbe', desc: 'Herb omelet with parmigiano and fresh herbs', ingredients: 'Farm eggs, parmigiano-reggiano, fresh herbs, olive oil, butter' },
          { name: 'Pancetta e Uova', desc: 'Crispy pancetta with farm eggs and toast', ingredients: 'Italian pancetta, farm eggs, rustic bread, olive oil' }
        ],
        'Dolci': [
          { name: 'Maritozzo Romano', desc: 'Sweet bread roll filled with whipped cream', ingredients: 'Sweet bread, whipped cream, candied fruit, powdered sugar' },
          { name: 'Biscotti della Nonna', desc: 'Traditional Italian cookies with espresso', ingredients: 'Almond biscotti, espresso, vin santo wine' }
        ]
      },
      // Lunch items - traditional Italian lunch
      1: {
        'Antipasti': [
          { name: 'Antipasto della Casa', desc: 'House selection of cured meats, cheeses, and marinated vegetables', ingredients: 'Prosciutto di Parma, mortadella, pecorino romano, mozzarella, olives, roasted peppers' },
          { name: 'Burrata Caprese', desc: 'Creamy burrata with heirloom tomatoes and fresh basil', ingredients: 'Burrata cheese, heirloom tomatoes, basil, extra virgin olive oil, aged balsamic' }
        ],
        'Primi Piatti': [
          { name: 'Spaghetti Cacio e Pepe', desc: 'Simple Roman pasta with pecorino and black pepper', ingredients: 'Spaghetti, pecorino romano, black pepper, pasta water' },
          { name: 'Risotto Milanese', desc: 'Creamy saffron risotto with parmigiano', ingredients: 'Arborio rice, saffron, vegetable stock, white wine, parmigiano, butter' },
          { name: 'Penne Arrabbiata', desc: 'Spicy tomato pasta with garlic and red peppers', ingredients: 'Penne pasta, San Marzano tomatoes, garlic, red peppers, olive oil' }
        ],
        'Dolci': [
          { name: 'Gelato Artigianale', desc: 'House-made gelato with seasonal flavors', ingredients: 'Milk, cream, sugar, vanilla, seasonal fruits' },
          { name: 'Affogato al Caffè', desc: 'Vanilla gelato drowned in hot espresso', ingredients: 'Vanilla gelato, hot espresso, amaretti cookies' }
        ]
      },
      // Dinner items - elegant Italian dinner
      2: {
        'Antipasti': [
          { name: 'Carpaccio di Manzo', desc: 'Thinly sliced raw beef with arugula, capers, and parmesan', ingredients: 'Beef tenderloin, arugula, capers, parmigiano-reggiano, lemon, olive oil' },
          { name: 'Bruschetta Trio', desc: 'Three varieties: classic tomato, ricotta & honey, mushroom & truffle', ingredients: 'Ciabatta bread, San Marzano tomatoes, ricotta cheese, honey, porcini mushrooms, truffle oil' },
          { name: 'Crudo di Tonno', desc: 'Raw tuna with citrus, olive oil, and sea salt', ingredients: 'Yellowfin tuna, lemon, orange, extra virgin olive oil, sea salt, capers' }
        ],
        'Primi Piatti': [
          { name: 'Osso Buco alla Milanese', desc: 'Braised veal shanks with saffron risotto and gremolata', ingredients: 'Veal shanks, arborio rice, saffron, gremolata, white wine, bone marrow' },
          { name: 'Pappardelle al Cinghiale', desc: 'Hand-rolled pasta with wild boar ragu and aged pecorino', ingredients: 'Fresh pappardelle, wild boar, San Marzano tomatoes, red wine, pecorino, rosemary' },
          { name: 'Branzino in Crosta di Sale', desc: 'Whole sea bass baked in herb salt crust with lemon oil', ingredients: 'Whole sea bass, coarse sea salt, fresh herbs, lemon, extra virgin olive oil' }
        ],
        'Dolci': [
          { name: 'Tiramisu della Casa', desc: 'Traditional mascarpone dessert with espresso-soaked ladyfingers', ingredients: 'Mascarpone, ladyfingers, espresso, marsala wine, cocoa powder, eggs' },
          { name: 'Panna Cotta ai Frutti di Bosco', desc: 'Vanilla bean panna cotta with mixed berry compote', ingredients: 'Heavy cream, vanilla bean, gelatin, mixed berries, sugar, lemon' },
          { name: 'Cannoli Siciliani', desc: 'Crispy shells filled with sweet ricotta and chocolate chips', ingredients: 'Cannoli shells, ricotta cheese, powdered sugar, chocolate chips, pistachios' }
        ]
      },
      // All Day items - Italian favorites
      3: {
        'Antipasti': [
          { name: 'Focaccia alle Olive', desc: 'Homemade focaccia with olives and rosemary', ingredients: 'Focaccia bread, Kalamata olives, rosemary, olive oil, sea salt' },
          { name: 'Mozzarella di Bufala', desc: 'Fresh buffalo mozzarella with tomatoes', ingredients: 'Buffalo mozzarella, cherry tomatoes, basil, olive oil, balsamic' }
        ],
        'Primi Piatti': [
          { name: 'Spaghetti Carbonara', desc: 'Classic Roman pasta with guanciale, pecorino, and farm eggs', ingredients: 'Spaghetti, guanciale, pecorino romano, farm eggs, black pepper' },
          { name: 'Risotto ai Porcini', desc: 'Creamy arborio rice with wild porcini mushrooms and truffle', ingredients: 'Arborio rice, porcini mushrooms, vegetable stock, white wine, truffle, parmigiano' }
        ],
        'Dolci': [
          { name: 'Gelato e Biscotti', desc: 'Selection of gelato with Italian cookies', ingredients: 'Assorted gelato, amaretti, biscotti, espresso' }
        ]
      },
      // Room Service items - Italian comfort
      4: {
        'Antipasti': [
          { name: 'Panettone Tradizionale', desc: 'Traditional sweet bread with candied fruit', ingredients: 'Panettone, candied fruit, butter, honey' }
        ],
        'Primi Piatti': [
          { name: 'Lasagne della Casa', desc: 'Traditional lasagna with meat sauce and three cheeses', ingredients: 'Pasta sheets, meat sauce, ricotta, mozzarella, parmigiano, béchamel' },
          { name: 'Pollo Parmigiana', desc: 'Breaded chicken with mozzarella and tomato sauce', ingredients: 'Chicken breast, mozzarella, tomato sauce, breadcrumbs, basil' }
        ],
        'Dolci': [
          { name: 'Gelato Sundae Italiano', desc: 'Gelato sundae with amaretto and nuts', ingredients: 'Vanilla gelato, amaretto liqueur, toasted almonds, whipped cream' }
        ]
      }
    }
  },
  'asian_fusion': {
    name: 'Asian Fusion',
    priceMultiplier: 1.8,
    menus: {
      0: { name: 'Morning Zen', desc: 'Light Asian breakfast with congee, dim sum, and tea ceremony' },
      1: { name: 'Midday Harmony', desc: 'Balanced lunch combining flavors from across Asia' },
      2: { name: 'Evening Dynasty', desc: 'Sophisticated dinner journey through Asian culinary traditions' },
      3: { name: 'Continuous Flow', desc: 'All-day menu featuring pan-Asian favorites and fusion creations' },
      4: { name: 'Imperial Room Service', desc: 'Premium Asian cuisine delivered with traditional tea service' }
    },
    categories: ['Dim Sum & Small Plates', 'Signature Mains', 'Sweet Harmony'],
    menuItems: {
      // Use same items for all menus for Asian Fusion for now
      0: {
        'Dim Sum & Small Plates': [
          { name: 'Xiao Long Bao', desc: 'Shanghai soup dumplings with pork and ginger in delicate wrappers', ingredients: 'Ground pork, ginger, scallions, dumpling wrapper, chicken stock, soy sauce' },
          { name: 'Gyoza Platter', desc: 'Pan-fried pork and chive dumplings with ponzu dipping sauce', ingredients: 'Ground pork, chives, garlic, dumpling wrapper, ponzu sauce, sesame oil' },
          { name: 'Korean BBQ Lettuce Wraps', desc: 'Marinated bulgogi beef with kimchi and ssam vegetables', ingredients: 'Bulgogi beef, butter lettuce, kimchi, cucumber, scallions, gochujang' },
          { name: 'Thai Spring Rolls', desc: 'Fresh vegetables and herbs wrapped in rice paper with peanut sauce', ingredients: 'Rice paper, lettuce, mint, cilantro, carrots, cucumber, peanut dipping sauce' }
        ],
        'Signature Mains': [
          { name: 'Miso Glazed Black Cod', desc: 'Buttery black cod marinated in sweet miso with shiitake mushrooms', ingredients: 'Black cod, white miso, mirin, sake, shiitake mushrooms, bok choy' },
          { name: 'Szechuan Mapo Tofu', desc: 'Silky tofu in spicy Szechuan peppercorn sauce with ground pork', ingredients: 'Silky tofu, ground pork, Szechuan peppercorns, doubanjiang, scallions, rice wine' },
          { name: 'Thai Green Curry', desc: 'Aromatic green curry with choice of protein, Thai eggplant, and basil', ingredients: 'Green curry paste, coconut milk, Thai basil, eggplant, fish sauce, palm sugar' },
          { name: 'Wagyu Beef Ramen', desc: 'Rich tonkotsu broth with wagyu beef, soft-boiled egg, and nori', ingredients: 'Wagyu beef, tonkotsu broth, ramen noodles, soft-boiled egg, nori, scallions' },
          { name: 'Peking Duck Service', desc: 'Traditional whole duck with pancakes, hoisin sauce, and vegetables', ingredients: 'Whole duck, hoisin sauce, cucumber, scallions, flour pancakes, five-spice' }
        ],
        'Sweet Harmony': [
          { name: 'Matcha Crème Brûlée', desc: 'Japanese green tea custard with caramelized sugar and red bean', ingredients: 'Heavy cream, matcha powder, egg yolks, sugar, red bean paste' },
          { name: 'Mango Sticky Rice', desc: 'Thai dessert with coconut sticky rice and fresh mango slices', ingredients: 'Glutinous rice, coconut milk, palm sugar, fresh mango, toasted sesame seeds' },
          { name: 'Korean Hotteok', desc: 'Sweet pancakes filled with brown sugar, cinnamon, and nuts', ingredients: 'Flour, brown sugar, cinnamon, chopped nuts, vegetable oil, yeast' }
        ]
      },
      1: { // Same items for lunch
        'Dim Sum & Small Plates': [
          { name: 'Xiao Long Bao', desc: 'Shanghai soup dumplings with pork and ginger in delicate wrappers', ingredients: 'Ground pork, ginger, scallions, dumpling wrapper, chicken stock, soy sauce' },
          { name: 'Gyoza Platter', desc: 'Pan-fried pork and chive dumplings with ponzu dipping sauce', ingredients: 'Ground pork, chives, garlic, dumpling wrapper, ponzu sauce, sesame oil' }
        ],
        'Signature Mains': [
          { name: 'Miso Glazed Black Cod', desc: 'Buttery black cod marinated in sweet miso with shiitake mushrooms', ingredients: 'Black cod, white miso, mirin, sake, shiitake mushrooms, bok choy' },
          { name: 'Thai Green Curry', desc: 'Aromatic green curry with choice of protein, Thai eggplant, and basil', ingredients: 'Green curry paste, coconut milk, Thai basil, eggplant, fish sauce, palm sugar' }
        ],
        'Sweet Harmony': [
          { name: 'Matcha Crème Brûlée', desc: 'Japanese green tea custard with caramelized sugar and red bean', ingredients: 'Heavy cream, matcha powder, egg yolks, sugar, red bean paste' }
        ]
      },
      2: { // Same items for dinner
        'Dim Sum & Small Plates': [
          { name: 'Xiao Long Bao', desc: 'Shanghai soup dumplings with pork and ginger in delicate wrappers', ingredients: 'Ground pork, ginger, scallions, dumpling wrapper, chicken stock, soy sauce' },
          { name: 'Korean BBQ Lettuce Wraps', desc: 'Marinated bulgogi beef with kimchi and ssam vegetables', ingredients: 'Bulgogi beef, butter lettuce, kimchi, cucumber, scallions, gochujang' }
        ],
        'Signature Mains': [
          { name: 'Wagyu Beef Ramen', desc: 'Rich tonkotsu broth with wagyu beef, soft-boiled egg, and nori', ingredients: 'Wagyu beef, tonkotsu broth, ramen noodles, soft-boiled egg, nori, scallions' },
          { name: 'Peking Duck Service', desc: 'Traditional whole duck with pancakes, hoisin sauce, and vegetables', ingredients: 'Whole duck, hoisin sauce, cucumber, scallions, flour pancakes, five-spice' }
        ],
        'Sweet Harmony': [
          { name: 'Mango Sticky Rice', desc: 'Thai dessert with coconut sticky rice and fresh mango slices', ingredients: 'Glutinous rice, coconut milk, palm sugar, fresh mango, toasted sesame seeds' }
        ]
      },
      3: { // All day items
        'Dim Sum & Small Plates': [
          { name: 'Thai Spring Rolls', desc: 'Fresh vegetables and herbs wrapped in rice paper with peanut sauce', ingredients: 'Rice paper, lettuce, mint, cilantro, carrots, cucumber, peanut dipping sauce' },
          { name: 'Gyoza Platter', desc: 'Pan-fried pork and chive dumplings with ponzu dipping sauce', ingredients: 'Ground pork, chives, garlic, dumpling wrapper, ponzu sauce, sesame oil' }
        ],
        'Signature Mains': [
          { name: 'Szechuan Mapo Tofu', desc: 'Silky tofu in spicy Szechuan peppercorn sauce with ground pork', ingredients: 'Silky tofu, ground pork, Szechuan peppercorns, doubanjiang, scallions, rice wine' },
          { name: 'Miso Glazed Black Cod', desc: 'Buttery black cod marinated in sweet miso with shiitake mushrooms', ingredients: 'Black cod, white miso, mirin, sake, shiitake mushrooms, bok choy' }
        ],
        'Sweet Harmony': [
          { name: 'Korean Hotteok', desc: 'Sweet pancakes filled with brown sugar, cinnamon, and nuts', ingredients: 'Flour, brown sugar, cinnamon, chopped nuts, vegetable oil, yeast' }
        ]
      },
      4: { // Room service items
        'Dim Sum & Small Plates': [
          { name: 'Gyoza Platter', desc: 'Pan-fried pork and chive dumplings with ponzu dipping sauce', ingredients: 'Ground pork, chives, garlic, dumpling wrapper, ponzu sauce, sesame oil' }
        ],
        'Signature Mains': [
          { name: 'Thai Green Curry', desc: 'Aromatic green curry with choice of protein, Thai eggplant, and basil', ingredients: 'Green curry paste, coconut milk, Thai basil, eggplant, fish sauce, palm sugar' },
          { name: 'Wagyu Beef Ramen', desc: 'Rich tonkotsu broth with wagyu beef, soft-boiled egg, and nori', ingredients: 'Wagyu beef, tonkotsu broth, ramen noodles, soft-boiled egg, nori, scallions' }
        ],
        'Sweet Harmony': [
          { name: 'Matcha Crème Brûlée', desc: 'Japanese green tea custard with caramelized sugar and red bean', ingredients: 'Heavy cream, matcha powder, egg yolks, sugar, red bean paste' }
        ]
      }
    }
  },
  'indian': {
    name: 'Indian',
    priceMultiplier: 1.4,
    menus: {
      0: { name: 'Subah ka Nashta', desc: 'Traditional Indian breakfast with fresh parathas, dosa, and masala chai' },
      1: { name: 'Dopahar ka Khana', desc: 'Authentic lunch thali with regional specialties and fresh naan' },
      2: { name: 'Shaam ka Bhojan', desc: 'Evening feast featuring tandoor specialties and aromatic curries' },
      3: { name: 'Har Waqt Special', desc: 'All-day favorites from across India\'s diverse culinary regions' },
      4: { name: 'Ghar Jaisa Khana', desc: 'Homestyle Indian comfort food delivered to your room' }
    },
    categories: ['Shuruaat (Appetizers)', 'Mukhya Vyanjan (Main Course)', 'Meetha (Desserts)'],
    menuItems: {
      // Breakfast - Indian morning items
      0: {
        'Shuruaat (Appetizers)': [
          { name: 'Masala Chai & Biscuits', desc: 'Traditional spiced tea with Indian biscuits', ingredients: 'Black tea, cardamom, ginger, cinnamon, milk, sugar, biscuits' }
        ],
        'Mukhya Vyanjan (Main Course)': [
          { name: 'Masala Dosa', desc: 'Crispy rice crepe filled with spiced potatoes', ingredients: 'Rice, lentils, potatoes, mustard seeds, curry leaves, turmeric, coconut chutney' },
          { name: 'Aloo Paratha', desc: 'Stuffed flatbread with spiced potatoes and yogurt', ingredients: 'Wheat flour, potatoes, cumin, coriander, yogurt, butter, pickles' }
        ],
        'Meetha (Desserts)': [
          { name: 'Sheera', desc: 'Sweet semolina pudding with nuts and saffron', ingredients: 'Semolina, ghee, sugar, milk, saffron, almonds, raisins' }
        ]
      },
      1: {
        'Shuruaat (Appetizers)': [
          { name: 'Samosa Chaat', desc: 'Crispy samosas topped with yogurt, chutneys, and fresh herbs', ingredients: 'Samosas, yogurt, tamarind chutney, mint chutney, onions, sev, cilantro' },
          { name: 'Tandoori Chicken Tikka', desc: 'Succulent chicken marinated in yogurt and spices, cooked in tandoor', ingredients: 'Chicken breast, yogurt, ginger-garlic paste, tandoori masala, lemon juice, onions' }
        ],
        'Mukhya Vyanjan (Main Course)': [
          { name: 'Dal Makhani', desc: 'Slow-cooked black lentils in creamy tomato gravy with butter and spices', ingredients: 'Black lentils, kidney beans, butter, cream, tomatoes, ginger, garlic, cumin' },
          { name: 'Palak Paneer', desc: 'Fresh cottage cheese cubes in spiced spinach gravy', ingredients: 'Paneer, spinach, onions, tomatoes, ginger-garlic paste, cumin, coriander, cream' },
          { name: 'Chole Bhature', desc: 'Spicy chickpea curry served with fluffy fried bread', ingredients: 'Chickpeas, onions, tomatoes, ginger-garlic, chole masala, flour, yogurt for bhature' }
        ],
        'Meetha (Desserts)': [
          { name: 'Kulfi Matka', desc: 'Traditional Indian ice cream served in earthen pot with nuts', ingredients: 'Full-fat milk, condensed milk, cardamom, pistachios, almonds, saffron' }
        ]
      },
      // Dinner - Full Indian feast
      2: {
        'Shuruaat (Appetizers)': [
          { name: 'Paneer Tikka', desc: 'Grilled cottage cheese cubes with bell peppers and aromatic spices', ingredients: 'Paneer, bell peppers, onions, yogurt, garam masala, turmeric, cumin' },
          { name: 'Papadum Platter', desc: 'Assorted crispy lentil wafers with pickles and chutneys', ingredients: 'Mixed lentil papadums, mango pickle, lime pickle, mint chutney, tamarind chutney' }
        ],
        'Mukhya Vyanjan (Main Course)': [
          { name: 'Butter Chicken', desc: 'Tender chicken in rich tomato-based creamy curry with aromatic spices', ingredients: 'Chicken, tomatoes, butter, cream, garam masala, fenugreek leaves, onions, ginger-garlic' },
          { name: 'Biryani Hyderabadi', desc: 'Fragrant basmati rice layered with spiced mutton and aromatic herbs', ingredients: 'Basmati rice, mutton, yogurt, saffron, fried onions, mint, coriander, whole spices' },
          { name: 'Rogan Josh', desc: 'Kashmiri lamb curry with aromatic spices and rich gravy', ingredients: 'Lamb, yogurt, onions, tomatoes, Kashmiri red chili, fennel powder, garam masala' }
        ],
        'Meetha (Desserts)': [
          { name: 'Gulab Jamun', desc: 'Soft milk dumplings soaked in rose-flavored sugar syrup', ingredients: 'Milk powder, flour, ghee, rose water, cardamom, sugar syrup, pistachios' },
          { name: 'Rasmalai', desc: 'Spongy cottage cheese balls in sweetened saffron milk', ingredients: 'Paneer, milk, sugar, cardamom, saffron, pistachios, almonds' },
          { name: 'Jalebi with Rabri', desc: 'Crispy spiral sweets with thick sweetened milk', ingredients: 'All-purpose flour, yogurt, saffron, sugar syrup, milk, condensed milk, cardamom, pistachios' }
        ]
      },
      // All day items
      3: {
        'Shuruaat (Appetizers)': [
          { name: 'Aloo Tikki', desc: 'Golden potato patties served with spicy chole and fresh chutneys', ingredients: 'Potatoes, chickpeas, ginger, green chilies, cumin seeds, coriander, mint chutney' }
        ],
        'Mukhya Vyanjan (Main Course)': [
          { name: 'Fish Curry Kerala Style', desc: 'Fresh fish in coconut milk curry with curry leaves and spices', ingredients: 'Fish fillets, coconut milk, curry leaves, mustard seeds, turmeric, red chilies, tamarind' },
          { name: 'Rajma Masala', desc: 'Kidney beans in thick spiced tomato gravy served with rice', ingredients: 'Kidney beans, onions, tomatoes, ginger-garlic, cumin, coriander, garam masala, bay leaves' }
        ],
        'Meetha (Desserts)': [
          { name: 'Gajar Ka Halwa', desc: 'Rich carrot pudding with ghee, milk, and dry fruits', ingredients: 'Carrots, full-fat milk, ghee, sugar, cardamom, cashews, raisins, almonds' }
        ]
      },
      // Room service items
      4: {
        'Shuruaat (Appetizers)': [
          { name: 'Samosa Chaat', desc: 'Crispy samosas topped with yogurt, chutneys, and fresh herbs', ingredients: 'Samosas, yogurt, tamarind chutney, mint chutney, onions, sev, cilantro' }
        ],
        'Mukhya Vyanjan (Main Course)': [
          { name: 'Butter Chicken', desc: 'Tender chicken in rich tomato-based creamy curry with aromatic spices', ingredients: 'Chicken, tomatoes, butter, cream, garam masala, fenugreek leaves, onions, ginger-garlic' },
          { name: 'Dal Makhani', desc: 'Slow-cooked black lentils in creamy tomato gravy with butter and spices', ingredients: 'Black lentils, kidney beans, butter, cream, tomatoes, ginger, garlic, cumin' }
        ],
        'Meetha (Desserts)': [
          { name: 'Gulab Jamun', desc: 'Soft milk dumplings soaked in rose-flavored sugar syrup', ingredients: 'Milk powder, flour, ghee, rose water, cardamom, sugar syrup, pistachios' }
        ]
      }
    }
  },
  'casual_american': {
    name: 'Casual American',
    priceMultiplier: 1.0,
    menus: {
      0: { name: 'All-American Breakfast', desc: 'Classic breakfast favorites to start your day right' },
      1: { name: 'Comfort Lunch', desc: 'Hearty lunch options featuring American comfort food classics' },
      2: { name: 'Dinner Classics', desc: 'Traditional American dinner favorites in a relaxed setting' },
      3: { name: 'Anytime Favorites', desc: 'Popular dishes available throughout the day' },
      4: { name: 'Room Service Comfort', desc: 'Comfort food delivered to your door' }
    },
    categories: ['Appetizers & Shareables', 'Main Attractions', 'Sweet Endings'],
    menuItems: {
      0: {
        'Appetizers & Shareables': [
          { name: 'Buffalo Wings', desc: 'Crispy chicken wings tossed in buffalo sauce with blue cheese dip', ingredients: 'Chicken wings, buffalo sauce, celery, blue cheese dressing, carrots' },
          { name: 'Mozzarella Sticks', desc: 'Golden-fried mozzarella with marinara dipping sauce', ingredients: 'Mozzarella cheese, bread crumbs, marinara sauce, Italian seasoning' }
        ],
        'Main Attractions': [
          { name: 'Classic Cheeseburger', desc: 'Juicy beef patty with American cheese, lettuce, tomato, and fries', ingredients: 'Ground beef, American cheese, lettuce, tomato, onion, pickle, brioche bun, fries' },
          { name: 'BBQ Ribs Platter', desc: 'Fall-off-the-bone pork ribs with tangy BBQ sauce and coleslaw', ingredients: 'Pork ribs, BBQ sauce, coleslaw, baked beans, cornbread' },
          { name: 'Fish & Chips', desc: 'Beer-battered cod with crispy fries and tartar sauce', ingredients: 'Cod fillet, beer batter, french fries, tartar sauce, malt vinegar, coleslaw' }
        ],
        'Sweet Endings': [
          { name: 'Apple Pie à la Mode', desc: 'Classic apple pie with vanilla ice cream and caramel drizzle', ingredients: 'Apples, pie crust, cinnamon, vanilla ice cream, caramel sauce' },
          { name: 'Chocolate Brownie Sundae', desc: 'Warm brownie with vanilla ice cream, hot fudge, and whipped cream', ingredients: 'Chocolate brownie, vanilla ice cream, hot fudge, whipped cream, cherry' }
        ]
      },
      1: { // Lunch - same items
        'Appetizers & Shareables': [
          { name: 'Loaded Nachos Supreme', desc: 'Crispy tortilla chips loaded with cheese, jalapeños, and all the fixings', ingredients: 'Tortilla chips, cheddar cheese, jalapeños, sour cream, guacamole, salsa, ground beef' },
          { name: 'Onion Rings Tower', desc: 'Crispy beer-battered onion rings stacked high with ranch dip', ingredients: 'Yellow onions, beer batter, flour, ranch dressing, paprika' }
        ],
        'Main Attractions': [
          { name: 'Chicken Fried Steak', desc: 'Breaded steak with country gravy, mashed potatoes, and green beans', ingredients: 'Cube steak, flour coating, country gravy, mashed potatoes, green beans' },
          { name: 'Meatloaf & Mash', desc: 'Homestyle meatloaf with garlic mashed potatoes and gravy', ingredients: 'Ground beef, breadcrumbs, eggs, mashed potatoes, beef gravy, green peas' }
        ],
        'Sweet Endings': [
          { name: 'New York Cheesecake', desc: 'Rich and creamy cheesecake with berry compote', ingredients: 'Cream cheese, graham cracker crust, sour cream, mixed berries, sugar' }
        ]
      },
      2: { // Dinner - same as lunch
        'Appetizers & Shareables': [
          { name: 'Buffalo Wings', desc: 'Crispy chicken wings tossed in buffalo sauce with blue cheese dip', ingredients: 'Chicken wings, buffalo sauce, celery, blue cheese dressing, carrots' }
        ],
        'Main Attractions': [
          { name: 'BBQ Ribs Platter', desc: 'Fall-off-the-bone pork ribs with tangy BBQ sauce and coleslaw', ingredients: 'Pork ribs, BBQ sauce, coleslaw, baked beans, cornbread' },
          { name: 'Classic Cheeseburger', desc: 'Juicy beef patty with American cheese, lettuce, tomato, and fries', ingredients: 'Ground beef, American cheese, lettuce, tomato, onion, pickle, brioche bun, fries' }
        ],
        'Sweet Endings': [
          { name: 'Apple Pie à la Mode', desc: 'Classic apple pie with vanilla ice cream and caramel drizzle', ingredients: 'Apples, pie crust, cinnamon, vanilla ice cream, caramel sauce' }
        ]
      },
      3: { // All day
        'Appetizers & Shareables': [
          { name: 'Mozzarella Sticks', desc: 'Golden-fried mozzarella with marinara dipping sauce', ingredients: 'Mozzarella cheese, bread crumbs, marinara sauce, Italian seasoning' }
        ],
        'Main Attractions': [
          { name: 'Fish & Chips', desc: 'Beer-battered cod with crispy fries and tartar sauce', ingredients: 'Cod fillet, beer batter, french fries, tartar sauce, malt vinegar, coleslaw' },
          { name: 'Meatloaf & Mash', desc: 'Homestyle meatloaf with garlic mashed potatoes and gravy', ingredients: 'Ground beef, breadcrumbs, eggs, mashed potatoes, beef gravy, green peas' }
        ],
        'Sweet Endings': [
          { name: 'Chocolate Brownie Sundae', desc: 'Warm brownie with vanilla ice cream, hot fudge, and whipped cream', ingredients: 'Chocolate brownie, vanilla ice cream, hot fudge, whipped cream, cherry' }
        ]
      },
      4: { // Room service
        'Appetizers & Shareables': [
          { name: 'Buffalo Wings', desc: 'Crispy chicken wings tossed in buffalo sauce with blue cheese dip', ingredients: 'Chicken wings, buffalo sauce, celery, blue cheese dressing, carrots' }
        ],
        'Main Attractions': [
          { name: 'Classic Cheeseburger', desc: 'Juicy beef patty with American cheese, lettuce, tomato, and fries', ingredients: 'Ground beef, American cheese, lettuce, tomato, onion, pickle, brioche bun, fries' }
        ],
        'Sweet Endings': [
          { name: 'New York Cheesecake', desc: 'Rich and creamy cheesecake with berry compote', ingredients: 'Cream cheese, graham cracker crust, sour cream, mixed berries, sugar' }
        ]
      }
    }
  }
};

// Function to determine restaurant cuisine type based on name
function getRestaurantCuisineType(restaurantName) {
  const name = restaurantName.toLowerCase();

  // Fine Dining detection (matches setup-test-data.js names)
  if (name.includes('fine') || name.includes('elegant') || name.includes('royal') || name.includes('premium') ||
    name.includes('le grand') || name.includes('executive dining') || name.includes('coral reef')) {
    return 'fine_dining';
  }

  // Italian detection
  if (name.includes('italian') || name.includes('pasta') || name.includes('pizza') || name.includes('romano') ||
    name.includes('trattoria') || name.includes('osteria')) {
    return 'italian';
  }

  // Asian/Japanese detection (matches setup-test-data.js names)
  if (name.includes('asian') || name.includes('oriental') || name.includes('zen') || name.includes('dynasty') ||
    name.includes('sakura') || name.includes('japanese') || name.includes('sushi') || name.includes('ramen')) {
    return 'asian_fusion';
  }

  // Indian detection
  if (name.includes('indian') || name.includes('curry') || name.includes('tandoor') || name.includes('spice') ||
    name.includes('maharaja') || name.includes('taj') || name.includes('delhi') || name.includes('mumbai')) {
    return 'indian';
  }

  // Default to casual American for others (cafés, bistros, grills, etc.)
  return 'casual_american';
}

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

async function getRestaurants(token, hotelId) {
  const res = await makeRequest(`${API_BASE_URL}/hotels/${hotelId}/restaurants`, {
    method: 'GET',
    headers: { ...authHeader(token) }
  });
  if (res.status !== 200) throw new Error(`Get restaurants failed: ${res.status}`);
  return res.data;
}

async function createMenu(token, hotelId, restaurantId, payload) {
  const res = await makeRequest(`${API_BASE_URL}/hotels/${hotelId}/restaurants/${restaurantId}/menus`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json', ...authHeader(token) },
    body: JSON.stringify(payload)
  });
  if (res.status !== 201 && res.status !== 200) throw new Error(`Create menu failed: ${res.status} ${JSON.stringify(res.data)}`);
  return res.data;
}

async function createCategory(token, hotelId, restaurantId, menuId, payload) {
  const res = await makeRequest(`${API_BASE_URL}/hotels/${hotelId}/restaurants/${restaurantId}/menus/${menuId}/categories`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json', ...authHeader(token) },
    body: JSON.stringify(payload)
  });
  if (res.status !== 201 && res.status !== 200) throw new Error(`Create category failed: ${res.status} ${JSON.stringify(res.data)}`);
  return res.data;
}

async function createItem(token, hotelId, restaurantId, menuId, payload) {
  const res = await makeRequest(`${API_BASE_URL}/hotels/${hotelId}/restaurants/${restaurantId}/menus/${menuId}/items`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json', ...authHeader(token) },
    body: JSON.stringify(payload)
  });
  if (res.status !== 201 && res.status !== 200) throw new Error(`Create item failed: ${res.status} ${JSON.stringify(res.data)}`);
  return res.data;
}

async function seedForRestaurant(token, hotel, restaurant) {
  console.log(`\n🍽️ Seeding restaurant: ${restaurant.name} (${restaurant.id}) in ${hotel.name}`);

  // Determine cuisine type based on restaurant name
  const cuisineType = getRestaurantCuisineType(restaurant.name);
  const cuisineData = RESTAURANT_CUISINES[cuisineType];
  console.log(`  🍴 Cuisine Type: ${cuisineData.name}`);

  const menuTypes = [0, 1, 2, 3, 4]; // Breakfast, Lunch, Dinner, All Day, Room Service

  for (let i = 0; i < 5; i++) {
    const menuInfo = cuisineData.menus[i];
    const menuPayload = {
      name: menuInfo.name,
      description: menuInfo.desc,
      type: menuTypes[i] ?? 3,
      isActive: true,
      displayOrder: i + 1,
      imageUrl: null
    };
    const menu = await createMenu(token, hotel.id, restaurant.id, menuPayload);
    console.log(`  ✅ Menu: ${menu.name} (${menu.id})`);

    // Create categories for this cuisine type
    const categoryIds = [];
    for (let c = 0; c < cuisineData.categories.length; c++) {
      const categoryName = cuisineData.categories[c];
      const cat = await createCategory(token, hotel.id, restaurant.id, menu.id, {
        name: categoryName,
        description: `Authentic ${categoryName.toLowerCase()} selection`,
        displayOrder: c + 1,
        imageUrl: null,
        icon: null
      });
      categoryIds.push({ id: cat.id, name: categoryName });
    }
    console.log(`    ✅ Categories: ${categoryIds.map(c => c.name).join(', ')}`);

    // Create menu-specific items for each category
    const menuSpecificItems = cuisineData.menuItems ? cuisineData.menuItems[i] : cuisineData.items;
    if (!menuSpecificItems) {
      console.log(`    ⚠️ No items defined for menu type ${i}, skipping...`);
      continue;
    }

    let itemCount = 0;
    for (const category of categoryIds) {
      const categoryItems = menuSpecificItems[category.name];
      if (!categoryItems || categoryItems.length === 0) {
        console.log(`    ⚠️ No items for category ${category.name} in menu ${i}`);
        continue;
      }

      const itemsPerCategory = Math.ceil(30 / categoryIds.length);

      for (let k = 0; k < itemsPerCategory && itemCount < 30 && k < categoryItems.length * 3; k++) {
        const itemTemplate = categoryItems[k % categoryItems.length];
        const itemNumber = k + 1;
        const variation = Math.floor(k / categoryItems.length);
        const itemName = variation > 0 ? `${itemTemplate.name} ${String.fromCharCode(65 + variation - 1)}` : itemTemplate.name;

        // Calculate realistic pricing based on cuisine type
        const basePriceRange = cuisineType === 'fine_dining' ? [35, 85] :
          cuisineType === 'asian_fusion' ? [18, 45] :
            cuisineType === 'italian' ? [16, 38] :
              cuisineType === 'indian' ? [14, 32] : [12, 28];
        const basePrice = basePriceRange[0] + Math.round(Math.random() * (basePriceRange[1] - basePriceRange[0]));

        await createItem(token, hotel.id, restaurant.id, menu.id, {
          menuCategoryId: category.id,
          name: itemName,
          description: itemTemplate.desc,
          basePrice,
          roomServicePrice: basePrice + Math.round(basePrice * 0.15), // 15% markup for room service
          isAvailable: true,
          isFeatured: (itemCount + 1) % 10 === 0,
          isSpicy: itemTemplate.name.toLowerCase().includes('spicy') || itemTemplate.desc.toLowerCase().includes('spicy') || (itemCount + 1) % 12 === 0,
          spicyLevel: itemTemplate.name.toLowerCase().includes('spicy') || itemTemplate.desc.toLowerCase().includes('spicy') ? (1 + ((itemCount + 1) % 3)) : 0,
          preparationTimeMinutes: cuisineType === 'fine_dining' ? (25 + (itemCount % 20)) :
            cuisineType === 'asian_fusion' ? (15 + (itemCount % 15)) :
              cuisineType === 'italian' ? (20 + (itemCount % 18)) :
                cuisineType === 'indian' ? (18 + (itemCount % 16)) : (12 + (itemCount % 12)),
          displayOrder: itemCount + 1,
          imageUrl: null,
          thumbnailUrl: null,
          ingredients: itemTemplate.ingredients,
          dietaryRestrictions: getDietaryRestrictions(itemTemplate.name, itemTemplate.ingredients),
          allergens: getAllergens(itemTemplate.ingredients)
        });

        itemCount++;
        if ((itemCount) % 10 === 0) console.log(`    ✅ ${itemCount}/30 items`);
      }
    }
  }
}

// Helper function to determine dietary restrictions
function getDietaryRestrictions(itemName, ingredients) {
  const restrictions = [];
  const name = itemName.toLowerCase();
  const ingredientList = ingredients.toLowerCase();

  if (!ingredientList.includes('meat') && !ingredientList.includes('chicken') && !ingredientList.includes('beef') &&
    !ingredientList.includes('pork') && !ingredientList.includes('duck') && !ingredientList.includes('lamb') &&
    !ingredientList.includes('fish') && !ingredientList.includes('seafood') && !ingredientList.includes('lobster')) {
    restrictions.push('Vegetarian');
  }

  if (!ingredientList.includes('cheese') && !ingredientList.includes('cream') && !ingredientList.includes('butter') &&
    !ingredientList.includes('milk') && !ingredientList.includes('egg') && !ingredientList.includes('mascarpone')) {
    restrictions.push('Vegan');
  }

  if (!ingredientList.includes('gluten') && !ingredientList.includes('flour') && !ingredientList.includes('bread') &&
    !ingredientList.includes('pasta') && !ingredientList.includes('noodle')) {
    restrictions.push('Gluten-Free');
  }

  return restrictions.length > 0 ? restrictions.join(', ') : null;
}

// Helper function to determine allergens
function getAllergens(ingredients) {
  const allergens = [];
  const ingredientList = ingredients.toLowerCase();

  if (ingredientList.includes('peanut') || ingredientList.includes('nut')) allergens.push('Nuts');
  if (ingredientList.includes('shellfish') || ingredientList.includes('lobster') || ingredientList.includes('shrimp')) allergens.push('Shellfish');
  if (ingredientList.includes('fish') || ingredientList.includes('salmon') || ingredientList.includes('cod')) allergens.push('Fish');
  if (ingredientList.includes('milk') || ingredientList.includes('cheese') || ingredientList.includes('cream')) allergens.push('Dairy');
  if (ingredientList.includes('egg')) allergens.push('Eggs');
  if (ingredientList.includes('soy') || ingredientList.includes('soybean')) allergens.push('Soy');
  if (ingredientList.includes('wheat') || ingredientList.includes('flour') || ingredientList.includes('gluten')) allergens.push('Wheat');

  return allergens.length > 0 ? allergens.join(', ') : null;
}

async function main() {
  console.log('🚀 Seeding Restaurant test data...');
  try {
    const token = await login();
    const hotels = await getHotels(token);
    if (!hotels || hotels.length === 0) throw new Error('No hotels found');

    for (const hotel of hotels) {
      console.log(`\n🏨 Processing hotel: ${hotel.name} (${hotel.id})`);

      // Get restaurants for this hotel
      const restaurants = await getRestaurants(token, hotel.id);
      if (!restaurants || restaurants.length === 0) {
        console.log(`  ⚠️ No restaurants found for ${hotel.name}. Please run setup-test-data.js first.`);
        continue;
      }

      console.log(`  Found ${restaurants.length} restaurants: ${restaurants.map(r => r.name).join(', ')}`);

      // Seed data for each restaurant
      for (const restaurant of restaurants) {
        await seedForRestaurant(token, hotel, restaurant);
      }
    }

    // Calculate and display totals
    const totalHotels = hotels.length;
    const totalRestaurants = hotels.reduce((sum, hotel) => {
      // Get restaurant count from the hotel (will be calculated during processing)
      return sum;
    }, 0);

    console.log('\n🎉 Restaurant test data seeded successfully');
    console.log('\n📈 Seeding Summary:');
    console.log(`   🏨 Hotels processed: ${totalHotels}`);
    console.log(`   🍽️ Expected restaurants per hotel: Grand Plaza (5), Business Center (4), Resort Paradise (5)`);
    console.log(`   🍽️ Total restaurants: ~14 restaurants`);
    console.log(`   📖 Menus per restaurant: 5`);
    console.log(`   🗂 Categories per menu: 3`);
    console.log(`   🍽️ Items per menu: 30`);
    console.log(`   📊 Total estimated items: ~2,100 menu items (14 restaurants × 5 menus × 30 items)`);
  } catch (err) {
    console.error('❌ Failed to seed restaurant data:', err.message);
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




