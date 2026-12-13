using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using ChickenEggSystem.BLL;

namespace ChickenEggSystem.UI
{
    public partial class RegistrationForm : Form
    {
        // Region -> Provinces
        Dictionary<string, List<string>> provinces =
            new Dictionary<string, List<string>>()
        {
            {
                "Region I - Ilocos Region",
                new List<string>
                {
                    "Ilocos Norte",
                    "Ilocos Sur",
                    "La Union",
                    "Pangasinan"
                }
            },
            {
                "Region II - Cagayan Valley",
                new List<string>
                {
                    "Batanes",
                    "Cagayan",
                    "Isabela",
                    "Nueva Vizcaya",
                    "Quirino"
                }
            },
            {
                "Region III - Central Luzon",
                new List<string>
                {
                    "Aurora",
                    "Bataan",
                    "Bulacan",
                    "Nueva Ecija",
                    "Pampanga",
                    "Tarlac",
                    "Zambales"
                }
            },
            {
                "Region IV-A - CALABARZON",
                new List<string>
                {
                    "Batangas",
                    "Cavite",
                    "Laguna",
                    "Quezon",
                    "Rizal"
                }
            },
            {
                "Region V - Bicol Region",
                new List<string>
                {
                    "Albay",
                    "Camarines Norte",
                    "Camarines Sur",
                    "Catanduanes",
                    "Masbate",
                    "Sorsogon"
                }
            },
            {
                "Region VI - Western Visayas",
                new List<string>
                {
                    "Aklan",
                    "Antique",
                    "Capiz",
                    "Guimaras",
                    "Iloilo"
                }
            },
            {
                "Region VII - Central Visayas",
                new List<string>
                {
                    "Bohol",
                    "Cebu"
                }
            },
            {
                "Region VIII - Eastern Visayas",
                new List<string>
                {
                    "Biliran",
                    "Eastern Samar",
                    "Leyte",
                    "Northern Samar",
                    "Samar",
                    "Southern Leyte"
                }
            },
            {
                "Region IX - Zamboanga Peninsula",
                new List<string>
                {
                    "Zamboanga del Norte",
                    "Zamboanga del Sur",
                    "Zamboanga Sibugay",
                    "Sulu"
                }
            },
            {
                "Region X - Northern Mindanao",
                new List<string>
                {
                    "Bukidnon",
                    "Camiguin",
                    "Lanao del Norte",
                    "Misamis Occidental",
                    "Misamis Oriental"
                }
            },
            {
                "Region XI - Davao Region",
                new List<string>
                {
                    "Davao de Oro",
                    "Davao del Norte",
                    "Davao del Sur",
                    "Davao Occidental",
                    "Davao Oriental"
                }
            },
            {
                "Region XII - SOCCSKSARGEN",
                new List<string>
                {
                    "Cotabato",
                    "Sarangani",
                    "South Cotabato",
                    "Sultan Kudarat"
                }
            },
            {
                "National Capital Region (NCR)",
                new List<string>
                {
                    "Metro Manila"
                }
            },
            {
                "Cordillera Administrative Region (CAR)",
                new List<string>
                {
                    "Abra",
                    "Apayao",
                    "Benguet",
                    "Ifugao",
                    "Kalinga",
                    "Mountain Province"
                }
            },
            {
                "Region XIII - Caraga",
                new List<string>
                {
                    "Agusan del Norte",
                    "Agusan del Sur",
                    "Dinagat Islands",
                    "Surigao del Norte",
                    "Surigao del Sur"
                }
            },
            {
                "Region IV-B - MIMAROPA",
                new List<string>
                {
                    "Marinduque",
                    "Occidental Mindoro",
                    "Oriental Mindoro",
                    "Palawan",
                    "Romblon"
                }
            },
            {
                "Negros Island Region (NIR)",
                new List<string>
                {
                    "Negros Occidental",
                    "Negros Oriental",
                    "Siquijor"
                }
            },
            {
                "Bangsamoro Autonomous Region in Muslim Mindanao (BARMM)",
                new List<string>
                {
                    "Basilan",
                    "Lanao del Sur",
                    "Maguindanao del Norte",
                    "Maguindanao del Sur",
                    "Tawi-Tawi",
                    "Special Geographic Area"
                }
            }
        };

        // Region -> all its municipalities (built automatically in the constructor)
        Dictionary<string, List<string>> regionMunicipalities =
            new Dictionary<string, List<string>>();

        // Province -> Municipalities
        Dictionary<string, List<string>> municipalities =
            new Dictionary<string, List<string>>()
        {
            // ===================== REGION I - ILOCOS REGION =====================
            { "Ilocos Norte", new List<string> {
                "Adams", "Bacarra", "Badoc", "Bangui", "Banna", "Burgos",
                "Carasi", "Currimao", "Dingras", "Dumalneg", "Marcos",
                "Nueva Era", "Pagudpud", "Paoay", "Pasuquin", "Piddig",
                "Pinili", "San Nicolas", "Sarrat", "Solsona", "Vintar" } },

            { "Ilocos Sur", new List<string> {
                "Alilem", "Banayoyo", "Bantay", "Burgos", "Cabugao", "Caoayan",
                "Cervantes", "Galimuyod", "Gregorio del Pilar", "Lidlidda",
                "Magsingal", "Nagbukel", "Narvacan", "Quirino", "Salcedo",
                "San Emilio", "San Esteban", "San Ildefonso", "San Juan",
                "San Vicente", "Santa", "Santa Catalina", "Santa Cruz",
                "Santa Lucia", "Santa Maria", "Santiago", "Santo Domingo",
                "Sigay", "Sinait", "Sugpon", "Suyo", "Tagudin" } },

            { "La Union", new List<string> {
                "Agoo", "Aringay", "Bacnotan", "Bagulin", "Balaoan", "Bangar",
                "Bauang", "Burgos", "Caba", "Luna", "Naguilian", "Pugo",
                "Rosario", "San Gabriel", "San Juan", "Santo Tomas", "Santol",
                "Sudipen", "Tubao" } },

            { "Pangasinan", new List<string> {
                "Agno", "Aguilar", "Alcala", "Anda", "Asingan", "Balungao",
                "Bani", "Basista", "Bautista", "Bayambang", "Binalonan",
                "Binmaley", "Bolinao", "Bugallon", "Burgos", "Calasiao",
                "Dasol", "Infanta", "Labrador", "Laoac", "Lingayen", "Mabini",
                "Malasiqui", "Manaoag", "Mangaldan", "Mangatarem", "Mapandan",
                "Natividad", "Pozorrubio", "Rosales", "San Fabian",
                "San Jacinto", "San Manuel", "San Nicolas", "San Quintin",
                "Santa Barbara", "Santa Maria", "Santo Tomas", "Sison", "Sual",
                "Tayug", "Umingan", "Urbiztondo", "Villasis" } },

            // ================== REGION II - CAGAYAN VALLEY ==================
            { "Batanes", new List<string> {
                "Basco", "Itbayat", "Ivana", "Mahatao", "Sabtang", "Uyugan" } },

            { "Cagayan", new List<string> {
                "Abulug", "Alcala", "Allacapan", "Amulung", "Aparri", "Baggao",
                "Ballesteros", "Buguey", "Calayan", "Camalaniugan", "Claveria",
                "Enrile", "Gattaran", "Gonzaga", "Iguig", "Lal-lo", "Lasam",
                "Pamplona", "Peñablanca", "Piat", "Rizal", "Sanchez Mira",
                "Santa Ana", "Santa Praxedes", "Santa Teresita", "Santo Niño",
                "Solana", "Tuao" } },

            { "Isabela", new List<string> {
                "Alicia", "Angadanan", "Aurora", "Benito Soliven", "Burgos",
                "Cabagan", "Cabatuan", "Cordon", "Delfin Albano", "Dinapigue",
                "Divilacan", "Echague", "Gamu", "Jones", "Luna", "Maconacon",
                "Mallig", "Naguilian", "Palanan", "Quezon", "Quirino", "Ramon",
                "Reina Mercedes", "Roxas", "San Agustin", "San Guillermo",
                "San Isidro", "San Manuel", "San Mariano", "San Mateo",
                "San Pablo", "Santa Maria", "Santo Tomas", "Tumauini" } },

            { "Nueva Vizcaya", new List<string> {
                "Alfonso Castaneda", "Ambaguio", "Aritao", "Bagabag", "Bambang",
                "Bayombong", "Diadi", "Dupax del Norte", "Dupax del Sur",
                "Kasibu", "Kayapa", "Quezon", "Santa Fe", "Solano",
                "Villaverde" } },

            { "Quirino", new List<string> {
                "Aglipay", "Cabarroguis", "Diffun", "Maddela", "Nagtipunan",
                "Saguday" } },

            // =================== REGION III - CENTRAL LUZON ===================
            { "Aurora", new List<string> {
                "Baler", "Casiguran", "Dilasag", "Dinalungan", "Dingalan",
                "Dipaculao", "Maria Aurora", "San Luis" } },

            { "Bataan", new List<string> {
                "Abucay", "Bagac", "Dinalupihan", "Hermosa", "Limay",
                "Mariveles", "Morong", "Orani", "Orion", "Pilar", "Samal" } },

            { "Bulacan", new List<string> {
                "Angat", "Balagtas", "Bocaue", "Bulacan", "Bustos", "Calumpit",
                "Doña Remedios Trinidad", "Guiguinto", "Hagonoy", "Marilao",
                "Norzagaray", "Obando", "Pandi", "Paombong", "Plaridel",
                "Pulilan", "San Ildefonso", "San Miguel", "San Rafael",
                "Santa Maria" } },

            { "Nueva Ecija", new List<string> {
                "Aliaga", "Bongabon", "Cabiao", "Carranglan", "Cuyapo",
                "Gabaldon", "General Mamerto Natividad", "General Tinio",
                "Guimba", "Jaen", "Laur", "Licab", "Llanera", "Lupao",
                "Nampicuan", "Pantabangan", "Peñaranda", "Quezon", "Rizal",
                "San Antonio", "San Isidro", "San Leonardo", "Santa Rosa",
                "Santo Domingo", "Talavera", "Talugtug", "Zaragoza" } },

            { "Pampanga", new List<string> {
                "Apalit", "Arayat", "Bacolor", "Candaba", "Floridablanca",
                "Guagua", "Lubao", "Macabebe", "Magalang", "Masantol", "Mexico",
                "Minalin", "Porac", "San Luis", "San Simon", "Santa Ana",
                "Santa Rita", "Santo Tomas", "Sasmuan" } },

            { "Tarlac", new List<string> {
                "Anao", "Bamban", "Camiling", "Capas", "Concepcion", "Gerona",
                "La Paz", "Mayantoc", "Moncada", "Paniqui", "Pura", "Ramos",
                "San Clemente", "San Jose", "San Manuel", "Santa Ignacia",
                "Victoria" } },

            { "Zambales", new List<string> {
                "Botolan", "Cabangan", "Candelaria", "Castillejos", "Iba",
                "Masinloc", "Palauig", "San Antonio", "San Felipe",
                "San Marcelino", "San Narciso", "Santa Cruz", "Subic" } },

            // =================== REGION IV-A - CALABARZON ===================
            { "Batangas", new List<string> {
                "Agoncillo", "Alitagtag", "Balayan", "Balete", "Bauan",
                "Calatagan", "Cuenca", "Ibaan", "Laurel", "Lemery", "Lian",
                "Lobo", "Mabini", "Malvar", "Mataasnakahoy", "Nasugbu",
                "Padre Garcia", "Rosario", "San Jose", "San Juan", "San Luis",
                "San Nicolas", "San Pascual", "Santa Teresita", "Taal",
                "Talisay", "Taysan", "Tingloy", "Tuy" } },

            { "Cavite", new List<string> {
                "Alfonso", "Amadeo", "General Emilio Aguinaldo",
                "General Mariano Alvarez", "Indang", "Kawit", "Magallanes",
                "Maragondon", "Mendez", "Naic", "Noveleta", "Rosario", "Silang",
                "Tanza", "Ternate" } },

            { "Laguna", new List<string> {
                "Alaminos", "Bay", "Calauan", "Cavinti", "Famy", "Kalayaan",
                "Liliw", "Los Baños", "Luisiana", "Lumban", "Mabitac",
                "Magdalena", "Majayjay", "Nagcarlan", "Paete", "Pagsanjan",
                "Pakil", "Pangil", "Pila", "Rizal", "Santa Cruz", "Santa Maria",
                "Siniloan", "Victoria" } },

            { "Quezon", new List<string> {
                "Agdangan", "Alabat", "Atimonan", "Buenavista", "Burdeos",
                "Calauag", "Candelaria", "Catanauan", "Dolores", "General Luna",
                "General Nakar", "Guinayangan", "Gumaca", "Infanta", "Jomalig",
                "Lopez", "Lucban", "Macalelon", "Mauban", "Mulanay",
                "Padre Burgos", "Pagbilao", "Panukulan", "Patnanungan", "Perez",
                "Pitogo", "Plaridel", "Polillo", "Quezon", "Real", "Sampaloc",
                "San Andres", "San Antonio", "San Francisco", "San Narciso",
                "Sariaya", "Tagkawayan", "Tiaong", "Unisan" } },

            { "Rizal", new List<string> {
                "Angono", "Baras", "Binangonan", "Cainta", "Cardona",
                "Jala-jala", "Morong", "Pililla", "Rodriguez", "San Mateo",
                "Tanay", "Taytay", "Teresa" } },

            // ==================== REGION V - BICOL REGION ====================
            { "Albay", new List<string> {
                "Bacacay", "Camalig", "Daraga", "Guinobatan", "Jovellar",
                "Libon", "Malilipot", "Malinao", "Manito", "Oas", "Pio Duran",
                "Polangui", "Rapu-Rapu", "Santo Domingo", "Tiwi" } },

            { "Camarines Norte", new List<string> {
                "Basud", "Capalonga", "Daet", "Jose Panganiban", "Labo",
                "Mercedes", "Paracale", "San Lorenzo Ruiz", "San Vicente",
                "Santa Elena", "Talisay", "Vinzons" } },

            { "Camarines Sur", new List<string> {
                "Baao", "Balatan", "Bato", "Bombon", "Buhi", "Bula", "Cabusao",
                "Calabanga", "Camaligan", "Canaman", "Caramoan", "Del Gallego",
                "Gainza", "Garchitorena", "Goa", "Lagonoy", "Libmanan", "Lupi",
                "Magarao", "Milaor", "Minalabac", "Nabua", "Ocampo", "Pamplona",
                "Pasacao", "Pili", "Presentacion", "Ragay", "Sagñay",
                "San Fernando", "San Jose", "Sipocot", "Siruma", "Tigaon",
                "Tinambac" } },

            { "Catanduanes", new List<string> {
                "Bagamanoc", "Baras", "Bato", "Caramoran", "Gigmoto", "Pandan",
                "Panganiban", "San Andres", "San Miguel", "Viga", "Virac" } },

            { "Masbate", new List<string> {
                "Aroroy", "Baleno", "Balud", "Batuan", "Cataingan", "Cawayan",
                "Claveria", "Dimasalang", "Esperanza", "Mandaon", "Milagros",
                "Mobo", "Monreal", "Palanas", "Pio V. Corpus", "Placer",
                "San Fernando", "San Jacinto", "San Pascual", "Uson" } },

            { "Sorsogon", new List<string> {
                "Barcelona", "Bulan", "Bulusan", "Casiguran", "Castilla",
                "Donsol", "Gubat", "Irosin", "Juban", "Magallanes", "Matnog",
                "Pilar", "Prieto Diaz", "Santa Magdalena" } },

            // ================= REGION VI - WESTERN VISAYAS =================
            { "Aklan", new List<string> {
                "Altavas", "Balete", "Banga", "Batan", "Buruanga", "Ibajay",
                "Kalibo", "Lezo", "Libacao", "Madalag", "Makato", "Malay",
                "Malinao", "Nabas", "New Washington", "Numancia", "Tangalan" } },

            { "Antique", new List<string> {
                "Anini-y", "Barbaza", "Belison", "Bugasong", "Caluya", "Culasi",
                "Tobias Fornier", "Hamtic", "Laua-an", "Libertad", "Pandan",
                "Patnongon", "San Jose", "San Remigio", "Sebaste", "Sibalom",
                "Tibiao", "Valderrama" } },

            { "Capiz", new List<string> {
                "Cuartero", "Dao", "Dumalag", "Dumarao", "Ivisan", "Jamindan",
                "Ma-ayon", "Mambusao", "Panay", "Panitan", "Pilar", "Pontevedra",
                "President Roxas", "Sapi-an", "Sigma", "Tapaz" } },

            { "Iloilo", new List<string> {
                "Ajuy", "Alimodian", "Anilao", "Badiangan", "Balasan", "Banate",
                "Barotac Nuevo", "Barotac Viejo", "Batad", "Bingawan", "Cabatuan",
                "Calinog", "Carles", "Concepcion", "Dingle", "Dueñas", "Dumangas",
                "Estancia", "Guimbal", "Igbaras", "Janiuay", "Lambunao", "Leganes",
                "Lemery", "Leon", "Maasin", "Miagao", "Mina", "New Lucena", "Oton",
                "Pavia", "Pototan", "San Dionisio", "San Enrique", "San Joaquin",
                "San Miguel", "San Rafael", "Santa Barbara", "Sara", "Tigbauan",
                "Tubungan", "Zarraga" } },

            { "Guimaras", new List<string> {
                "Buenavista", "Jordan", "Nueva Valencia", "San Lorenzo", "Sibunag" } },

            // ================ REGION VII - CENTRAL VISAYAS ================
            { "Bohol", new List<string> {
                "Alburquerque", "Alicia", "Anda", "Antequera", "Baclayon",
                "Balilihan", "Batuan", "Bien Unido", "Bilar", "Buenavista",
                "Calape", "Candijay", "Carmen", "Catigbian", "Clarin",
                "Corella", "Cortes", "Dagohoy", "Danao", "Dauis", "Dimiao",
                "Duero", "Garcia Hernandez", "Getafe", "Guindulman", "Inabanga",
                "Jagna", "Lila", "Loay", "Loboc", "Loon", "Mabini",
                "Maribojoc", "Panglao", "Pilar", "President Carlos P. Garcia",
                "Sagbayan", "San Isidro", "San Miguel", "Sevilla",
                "Sierra Bullones", "Sikatuna", "Talibon", "Trinidad",
                "Tubigon", "Ubay", "Valencia" } },

            { "Cebu", new List<string> {
                "Alcantara", "Alcoy", "Alegria", "Aloguinsan", "Argao",
                "Asturias", "Badian", "Balamban", "Bantayan", "Barili",
                "Boljoon", "Borbon", "Carmen", "Catmon", "Compostela",
                "Consolacion", "Cordova", "Daanbantayan", "Dalaguete",
                "Dumanjug", "Ginatilan", "Liloan", "Madridejos", "Malabuyoc",
                "Medellin", "Minglanilla", "Moalboal", "Oslob", "Pilar",
                "Pinamungajan", "Poro", "Ronda", "Samboan", "San Fernando",
                "San Francisco", "San Remigio", "Santa Fe", "Santander",
                "Sibonga", "Sogod", "Tabogon", "Tabuelan", "Tuburan",
                "Tudela" } },

            // =============== REGION VIII - EASTERN VISAYAS ===============
            { "Biliran", new List<string> {
                "Almeria", "Biliran", "Cabucgayan", "Caibiran", "Culaba",
                "Kawayan", "Maripipi", "Naval" } },

            { "Eastern Samar", new List<string> {
                "Arteche", "Balangiga", "Balangkayan", "Can-avid", "Dolores",
                "General Macarthur", "Giporlos", "Guiuan", "Hernani", "Jipapad",
                "Lawaan", "Llorente", "Maslog", "Maydolong", "Mercedes", "Oras",
                "Quinapondan", "Salcedo", "San Julian", "San Policarpo",
                "Sulat", "Taft" } },

            { "Leyte", new List<string> {
                "Abuyog", "Alangalang", "Albuera", "Babatngon", "Barugo",
                "Bato", "Burauen", "Calubian", "Capoocan", "Carigara", "Dagami",
                "Dulag", "Hilongos", "Hindang", "Inopacan", "Isabel", "Jaro",
                "Javier", "Julita", "Kananga", "La Paz", "Leyte", "Macarthur",
                "Mahaplag", "Matag-ob", "Matalom", "Mayorga", "Merida", "Palo",
                "Palompon", "Pastrana", "San Isidro", "San Miguel", "Santa Fe",
                "Tabango", "Tabontabon", "Tanauan", "Tolosa", "Tunga",
                "Villaba" } },

            { "Northern Samar", new List<string> {
                "Allen", "Biri", "Bobon", "Capul", "Catarman", "Catubig",
                "Gamay", "Laoang", "Lapinig", "Las Navas", "Lavezares",
                "Lope de Vega", "Mapanas", "Mondragon", "Palapag", "Pambujan",
                "Rosario", "San Antonio", "San Isidro", "San Jose", "San Roque",
                "San Vicente", "Silvino Lobos", "Victoria" } },

            { "Samar", new List<string> {
                "Almagro", "Basey", "Calbiga", "Daram", "Gandara", "Hinabangan",
                "Jiabong", "Marabut", "Matuguinao", "Motiong", "Pagsanghan",
                "Paranas", "Pinabacdao", "San Jorge", "San Jose de Buan",
                "San Sebastian", "Santa Margarita", "Santa Rita", "Santo Niño",
                "Tagapul-an", "Talalora", "Tarangnan", "Villareal",
                "Zumarraga" } },

            { "Southern Leyte", new List<string> {
                "Anahawan", "Bontoc", "Hinunangan", "Hinundayan", "Libagon",
                "Liloan", "Limasawa", "Macrohon", "Malitbog", "Padre Burgos",
                "Pintuyan", "Saint Bernard", "San Francisco", "San Juan",
                "San Ricardo", "Silago", "Sogod", "Tomas Oppus" } },

            // ============= REGION IX - ZAMBOANGA PENINSULA =============
            { "Sulu", new List<string> {
                "Hadji Panglima Tahil", "Indanan", "Jolo", "Kalingalan Caluang",
                "Lugus", "Luuk", "Maimbung", "Old Panamao", "Omar", "Pandami",
                "Pangutaran", "Panglima Estino", "Parang", "Pata", "Patikul",
                "Siasi", "Talipao", "Tapul", "Tongkil" } },

            { "Zamboanga del Norte", new List<string> {
                "Baliguian", "Godod", "Gutalac", "Jose Dalman", "Kalawit",
                "Katipunan", "La Libertad", "Labason", "Leon T. Postigo",
                "Liloy", "Manukan", "Mutia", "Piñan", "Polanco",
                "President Manuel A. Roxas", "Rizal", "Salug",
                "Sergio Osmeña Sr.", "Siayan", "Sibuco", "Sibutad",
                "Sindangan", "Siocon", "Sirawai", "Tampilisan" } },

            { "Zamboanga del Sur", new List<string> {
                "Aurora", "Bayog", "Dimataling", "Dinas", "Dumalinao",
                "Dumingag", "Guipos", "Josefina", "Kumalarang", "Labangan",
                "Lakewood", "Lapuyan", "Mahayag", "Margosatubig", "Midsalip",
                "Molave", "Pitogo", "Ramon Magsaysay", "San Miguel",
                "San Pablo", "Sominot", "Tabina", "Tambulig", "Tigbao",
                "Tukuran", "Vincenzo A. Sagun" } },

            { "Zamboanga Sibugay", new List<string> {
                "Alicia", "Buug", "Diplahan", "Imelda", "Ipil", "Kabasalan",
                "Mabuhay", "Malangas", "Naga", "Olutanga", "Payao",
                "Roseller Lim", "Siay", "Talusan", "Titay", "Tungawan" } },

            // ============== REGION X - NORTHERN MINDANAO ==============
            { "Bukidnon", new List<string> {
                "Baungon", "Cabanglasan", "Damulog", "Dangcagan", "Don Carlos",
                "Impasug-ong", "Kadingilan", "Kalilangan", "Kibawe", "Kitaotao",
                "Lantapan", "Libona", "Malitbog", "Manolo Fortich", "Maramag",
                "Pangantucan", "Quezon", "San Fernando", "Sumilao",
                "Talakag" } },

            { "Camiguin", new List<string> {
                "Catarman", "Guinsiliban", "Mahinog", "Mambajao", "Sagay" } },

            { "Lanao del Norte", new List<string> {
                "Bacolod", "Baloi", "Baroy", "Kapatagan", "Kauswagan",
                "Kolambugan", "Lala", "Linamon", "Magsaysay", "Maigo",
                "Matungao", "Munai", "Nunungan", "Pantao Ragat", "Pantar",
                "Poona Piagapo", "Salvador", "Sapad", "Sultan Naga Dimaporo",
                "Tagoloan", "Tangcal", "Tubod" } },

            { "Misamis Occidental", new List<string> {
                "Aloran", "Baliangao", "Bonifacio", "Calamba", "Clarin",
                "Concepcion", "Don Victoriano", "Jimenez", "Lopez Jaena",
                "Panaon", "Plaridel", "Sapang Dalaga", "Sinacaban",
                "Tudela" } },

            { "Misamis Oriental", new List<string> {
                "Alubijid", "Balingasag", "Balingoan", "Binuangan", "Claveria",
                "Gitagum", "Initao", "Jasaan", "Kinoguitan", "Lagonglong",
                "Laguindingan", "Libertad", "Lugait", "Magsaysay", "Manticao",
                "Medina", "Naawan", "Opol", "Salay", "Sugbongcogon", "Tagoloan",
                "Talisayan", "Villanueva" } },

            // ================== REGION XI - DAVAO REGION ==================
            { "Davao de Oro", new List<string> {
                "Compostela", "Laak", "Mabini", "Maco", "Maragusan", "Mawab",
                "Monkayo", "Montevista", "Nabunturan", "New Bataan",
                "Pantukan" } },

            { "Davao del Norte", new List<string> {
                "Asuncion", "Braulio E. Dujali", "Carmen", "Kapalong",
                "New Corella", "Santo Tomas", "Sawata", "Talaingod" } },

            { "Davao del Sur", new List<string> {
                "Bansalan", "Hagonoy", "Kiblawan", "Magsaysay", "Malalag",
                "Matanao", "Padada", "Santa Cruz", "Sulop" } },

            { "Davao Occidental", new List<string> {
                "Don Marcelino", "Jose Abad Santos", "Malita", "Santa Maria",
                "Sarangani" } },

            { "Davao Oriental", new List<string> {
                "Baganga", "Banaybanay", "Boston", "Caraga", "Cateel",
                "Governor Generoso", "Lupon", "Manay", "San Isidro",
                "Tarragona" } },

            // =============== REGION XII - SOCCSKSARGEN ===============
            { "Cotabato", new List<string> {
                "Alamada", "Aleosan", "Antipas", "Arakan", "Banisilan",
                "Carmen", "Kabacan", "Libungan", "M'Lang", "Magpet", "Makilala",
                "Matalam", "Midsayap", "Pigkawayan", "Pikit", "President Roxas",
                "Tulunan" } },

            { "Sarangani", new List<string> {
                "Alabel", "Glan", "Kiamba", "Maasim", "Maitum", "Malapatan",
                "Malungon" } },

            { "South Cotabato", new List<string> {
                "Banga", "Lake Sebu", "Norala", "Polomolok", "Santo Niño",
                "Surallah", "T'Boli", "Tampakan", "Tantangan", "Tupi" } },

            { "Sultan Kudarat", new List<string> {
                "Bagumbayan", "Columbio", "Esperanza", "Isulan", "Kalamansig",
                "Lambayong", "Lebak", "Lutayan", "Palimbang",
                "President Quirino", "Senator Ninoy Aquino" } },

            // ============ NATIONAL CAPITAL REGION (NCR) ============
            { "Metro Manila", new List<string> {
                "Caloocan City", "Las Piñas City", "Makati City",
                "Malabon City", "Mandaluyong City", "Manila City",
                "Marikina City", "Muntinlupa City", "Navotas City",
                "Parañaque City", "Pasay City", "Pasig City", "Pateros",
                "Quezon City", "San Juan City", "Taguig City",
                "Valenzuela City" } },

            // ========= CORDILLERA ADMINISTRATIVE REGION (CAR) =========
            { "Abra", new List<string> {
                "Bangued", "Boliney", "Bucay", "Bucloc", "Daguioman", "Danglas",
                "Dolores", "La Paz", "Lacub", "Lagangilang", "Lagayan",
                "Langiden", "Licuan-Baay", "Luba", "Malibcong", "Manabo",
                "Peñarrubia", "Pidigan", "Pilar", "Sallapadan", "San Isidro",
                "San Juan", "San Quintin", "Tayum", "Tineg", "Tubo",
                "Villaviciosa" } },

            { "Apayao", new List<string> {
                "Calanasan", "Conner", "Flora", "Kabugao", "Luna", "Pudtol",
                "Santa Marcela" } },

            { "Benguet", new List<string> {
                "Atok", "Bakun", "Bokod", "Buguias", "Itogon", "Kabayan",
                "Kapangan", "Kibungan", "La Trinidad", "Mankayan", "Sablan",
                "Tuba", "Tublay" } },

            { "Ifugao", new List<string> {
                "Aguinaldo", "Alfonso Lista", "Asipulo", "Banaue", "Hingyon",
                "Hungduan", "Kiangan", "Lagawe", "Lamut", "Mayoyao",
                "Tinoc" } },

            { "Kalinga", new List<string> {
                "Balbalan", "Lubuagan", "Pasil", "Pinukpuk", "Rizal",
                "Tanudan", "Tinglayan" } },

            { "Mountain Province", new List<string> {
                "Barlig", "Bauko", "Besao", "Bontoc", "Natonin", "Paracelis",
                "Sabangan", "Sadanga", "Sagada", "Tadian" } },

            // ====================== REGION XIII - CARAGA ======================
            { "Agusan del Norte", new List<string> {
                "Buenavista", "Carmen", "Jabonga", "Kitcharao", "Las Nieves",
                "Magallanes", "Nasipit", "Remedios T. Romualdez", "Santiago",
                "Tubay" } },

            { "Agusan del Sur", new List<string> {
                "Bunawan", "Esperanza", "La Paz", "Loreto", "Prosperidad",
                "Rosario", "San Francisco", "San Luis", "Santa Josefa",
                "Sibagat", "Talacogon", "Trento", "Veruela" } },

            { "Dinagat Islands", new List<string> {
                "Basilisa", "Cagdianao", "Dinagat", "Libjo", "Loreto",
                "San Jose", "Tubajon" } },

            { "Surigao del Norte", new List<string> {
                "Alegria", "Bacuag", "Burgos", "Claver", "Dapa", "Del Carmen",
                "General Luna", "Gigaquit", "Mainit", "Malimono", "Pilar",
                "Placer", "San Benito", "San Francisco", "San Isidro",
                "Santa Monica", "Sison", "Socorro", "Tagana-an", "Tubod" } },

            { "Surigao del Sur", new List<string> {
                "Barobo", "Bayabas", "Cagwait", "Cantilan", "Carmen",
                "Carrascal", "Cortes", "Hinatuan", "Lanuza", "Lianga", "Lingig",
                "Madrid", "Marihatag", "San Agustin", "San Miguel", "Tagbina",
                "Tago" } },

            // ================== REGION IV-B - MIMAROPA ==================
            { "Marinduque", new List<string> {
                "Boac", "Buenavista", "Gasan", "Mogpog", "Santa Cruz",
                "Torrijos" } },

            { "Occidental Mindoro", new List<string> {
                "Abra de Ilog", "Calintaan", "Looc", "Lubang", "Magsaysay",
                "Mamburao", "Paluan", "Rizal", "Sablayan", "San Jose",
                "Santa Cruz" } },

            { "Oriental Mindoro", new List<string> {
                "Baco", "Bansud", "Bongabong", "Bulalacao", "Gloria",
                "Mansalay", "Naujan", "Pinamalayan", "Pola", "Puerto Galera",
                "Roxas", "San Teodoro", "Socorro", "Victoria" } },

            { "Palawan", new List<string> {
                "Aborlan", "Agutaya", "Araceli", "Balabac", "Bataraza",
                "Brooke's Point", "Busuanga", "Cagayancillo", "Coron", "Culion",
                "Cuyo", "Dr. Jose P. Rizal", "Dumaran", "El Nido", "Kalayaan",
                "Linapacan", "Magsaysay", "Narra", "Quezon", "Roxas",
                "San Vicente", "Sofronio Española", "Taytay" } },

            { "Romblon", new List<string> {
                "Alcantara", "Banton", "Cajidiocan", "Calatrava", "Concepcion",
                "Corcuera", "Ferrol", "Looc", "Magdiwang", "Odiongan",
                "Romblon", "San Agustin", "San Andres", "San Fernando",
                "San Jose", "Santa Fe", "Santa Maria" } },

            // ============== NEGROS ISLAND REGION (NIR) ==============
            { "Negros Occidental", new List<string> {
                "Binalbagan", "Calatrava", "Candoni", "Cauayan",
                "Enrique B. Magalona", "Hinigaran", "Hinoba-an", "Ilog",
                "Isabela", "La Castellana", "Manapla", "Moises Padilla",
                "Murcia", "Pontevedra", "Pulupandan", "Salvador Benedicto",
                "San Enrique", "Toboso", "Valladolid" } },

            { "Negros Oriental", new List<string> {
                "Amlan", "Ayungon", "Bacong", "Basay", "Bindoy", "Dauin",
                "Jimalalud", "La Libertad", "Mabinay", "Manjuyod", "Pamplona",
                "San Jose", "Santa Catalina", "Siaton", "Sibulan", "Tayasan",
                "Valencia", "Vallehermoso", "Zamboanguita" } },

            { "Siquijor", new List<string> {
                "Enrique Villanueva", "Larena", "Lazi", "Maria", "San Juan",
                "Siquijor" } },

            // ======== BANGSAMORO AUTONOMOUS REGION (BARMM) ========
            { "Basilan", new List<string> {
                "Akbar", "Al-Barka", "Hadji Mohammad Ajul", "Hadji Muhtamad",
                "Lantawan", "Maluso", "Sumisip", "Tabuan-Lasa", "Tipo-Tipo",
                "Tuburan", "Ungkaya Pukan" } },

            { "Lanao del Sur", new List<string> {
                "Amai Manabilang", "Bacolod-Kalawi", "Balabagan", "Balindong",
                "Bayang", "Binidayan", "Bubong", "Buadiposo-Buntong", "Butig",
                "Calanogas", "Ditsaan-Ramain", "Ganassi", "Kapai", "Kapatagan",
                "Lumba-Bayabao", "Lumbaca-Unayan", "Lumbatan", "Lumbayanague",
                "Madalum", "Madamba", "Maguing", "Malabang", "Marantao",
                "Marogong", "Masiu", "Mulondo", "Pagayawan", "Piagapo",
                "Picong", "Poona Bayabao", "Pualas", "Saguiaran",
                "Sultan Dumalondong", "Tagoloan II", "Tamparan", "Taraka",
                "Tubaran", "Tugaya", "Wao" } },

            { "Maguindanao del Norte", new List<string> {
                "Barira", "Buldon", "Datu Blah T. Sinsuat", "Datu Odin Sinsuat",
                "Kabuntalan", "Matanog", "Northern Kabuntalan", "Parang",
                "Sultan Kudarat", "Sultan Mastura", "Talitay", "Upi" } },

            { "Maguindanao del Sur", new List<string> {
                "Ampatuan", "Buluan", "Datu Abdullah Sangki",
                "Datu Anggal Midtimbang", "Datu Hoffer Ampatuan", "Datu Paglas",
                "Datu Piang", "Datu Salibo", "Datu Saudi Ampatuan", "Datu Unsay",
                "General S.K. Pendatun", "Guindulungan", "Mamasapano",
                "Mangudadatu", "Pagagawan", "Pagalungan", "Paglat", "Pandag",
                "Rajah Buayan", "Shariff Aguak", "Shariff Saydona Mustapha",
                "South Upi", "Sultan sa Barongis", "Talayan" } },

            { "Tawi-Tawi", new List<string> {
                "Bongao", "Languyan", "Mapun", "Panglima Sugala", "Sapa-Sapa",
                "Sibutu", "Simunul", "Sitangkai", "South Ubian", "Tandubas",
                "Turtle Islands" } },

            { "Special Geographic Area", new List<string> {
                "Kadayangan", "Kapalawan", "Old Kaabakan" } }
        };

        public RegistrationForm()
        {
            InitializeComponent();
            AppIcon.StandardizeFormLayout(this, new Size(561, 688));
            AppIcon.Apply(this);

            // Build each region's full municipality list from its provinces
            foreach (var region in provinces)
            {
                regionMunicipalities[region.Key] = region.Value
                    .Where(p => municipalities.ContainsKey(p))
                    .SelectMany(p => municipalities[p])
                    .Distinct()
                    .OrderBy(m => m)
                    .ToList();
            }

            // Fill the Region box from the dictionary so the names always match
            cmbRegion.Items.Clear();
            cmbRegion.Items.AddRange(provinces.Keys.ToArray());
        }

        private void cmbRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbProvince.Items.Clear();
            cmbMunicipality.Items.Clear();

            string selectedRegion = cmbRegion.Text;

            if (provinces.ContainsKey(selectedRegion))
            {
                cmbProvince.Items.AddRange(provinces[selectedRegion].ToArray());
            }

            // Show all municipalities of the region right away
            if (regionMunicipalities.ContainsKey(selectedRegion))
            {
                cmbMunicipality.Items.AddRange(
                    regionMunicipalities[selectedRegion].ToArray());
            }
        }

        private void cmbProvince_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbMunicipality.Items.Clear();

            string selectedProvince = cmbProvince.Text;

            // Narrow the list to the chosen province
            if (municipalities.ContainsKey(selectedProvince))
            {
                cmbMunicipality.Items.AddRange(
                    municipalities[selectedProvince].ToArray());
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = ckbPassword.Checked ? '\0' : '*';
            txtConfirmPassword.PasswordChar = ckbPassword.Checked ? '\0' : '*';
        }

        private void NumericTextBox_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            if (e.KeyChar == '\b' || sender is not TextBox textBox)
                return;

            int maxLength = textBox == txtPhoneNum ? 11 : 4;
            if (textBox.TextLength >= maxLength && textBox.SelectionLength == 0)
                e.Handled = true;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPassword.Text) ||
                string.IsNullOrWhiteSpace(txtLastname.Text) ||
                string.IsNullOrWhiteSpace(txtFirstname.Text) ||
                string.IsNullOrWhiteSpace(txtPhoneNum.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                cmbRegion.SelectedIndex == -1 ||
                cmbProvince.SelectedIndex == -1 ||
                cmbMunicipality.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtStreetName.Text) ||
                string.IsNullOrWhiteSpace(txtBarangay.Text) ||
                string.IsNullOrWhiteSpace(txtPostalCode.Text))
            {
                MessageBox.Show("Please complete all required fields.");
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Password and confirm password do not match.");
                return;
            }

            if (txtPhoneNum.Text.Length < 10 || txtPhoneNum.Text.Length > 11 ||
                !txtPhoneNum.Text.All(char.IsDigit))
            {
                MessageBox.Show(
                    "Phone number must contain 10 or 11 digits.",
                    "Invalid Phone Number",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtPhoneNum.Focus();
                return;
            }

            if (!txtEmail.Text.Trim().EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Email address must end with @gmail.com.",
                    "Invalid Email Address",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (txtPostalCode.Text.Length > 4 || !txtPostalCode.Text.All(char.IsDigit))
            {
                MessageBox.Show(
                    "Postal code must contain numbers only and be no more than 4 digits.",
                    "Invalid Postal Code",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtPostalCode.Focus();
                return;
            }

            string fullName = string.Join(" ", new[]
            {
                txtFirstname.Text.Trim(),
                txtMiddlename.Text.Trim(),
                txtLastname.Text.Trim()
            }.Where(name => !string.IsNullOrWhiteSpace(name)));

            UserService userService = new UserService();
            string result = userService.RegisterCustomer(
                fullName,
                txtFirstname.Text.Trim(),
                txtMiddlename.Text.Trim(),
                txtLastname.Text.Trim(),
                txtUserName.Text.Trim(),
                txtPassword.Text,
                txtConfirmPassword.Text,
                txtEmail.Text.Trim(),
                txtPhoneNum.Text.Trim(),
                cmbRegion.Text,
                cmbProvince.Text,
                cmbMunicipality.Text,
                txtBarangay.Text.Trim(),
                txtStreetName.Text.Trim(),
                txtPostalCode.Text.Trim()
            );

            if (!result.StartsWith(
                    "Registration successful!",
                    StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    result,
                    "Registration Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                SaveRegistration();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    result + "\n\nThe account was created, but the additional registration details could not be exported:\n" + ex.Message,
                    "Registration Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                Close();
                return;
            }

            MessageBox.Show(
                "REGISTRATION SUCCESSFUL!\n" + result + "\n\n" +
                "Username: " + txtUserName.Text +
                "\nName: " + txtFirstname.Text + " " +
                txtMiddlename.Text + " " + txtLastname.Text +
                "\nPhone: " + txtPhoneNum.Text +
                "\nEmail: " + txtEmail.Text +
                "\nRegion: " + cmbRegion.Text +
                "\nProvince: " + cmbProvince.Text +
                "\nMunicipality: " + cmbMunicipality.Text +
                "\nBarangay: " + txtBarangay.Text +
                "\nStreet: " + txtStreetName.Text +
                "\nPostal Code: " + txtPostalCode.Text +
                "\n\nAdditional registration details saved to:\n" + RegistrationFile,
                "Registration Confirmation",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            Close();
        }

        // The file is created next to the program (bin\Debug while testing)
        private string RegistrationFile
        {
            get { return Path.Combine(Application.StartupPath, "registrations.csv"); }
        }

        private static string Csv(string value)
        {
            value = (value ?? "").Trim();
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private void SaveRegistration()
        {
            bool isNewFile = !File.Exists(RegistrationFile);
            var sb = new StringBuilder();

            if (isNewFile)
            {
                sb.AppendLine(
                    "DateRegistered,Username,Lastname,Firstname,Middlename,Phone,Email," +
                    "Region,Province,Municipality,Barangay,Street,PostalCode");
            }

            sb.AppendLine(string.Join(",", new[]
            {
                Csv(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                Csv(txtUserName.Text),
                Csv(txtLastname.Text),
                Csv(txtFirstname.Text),
                Csv(txtMiddlename.Text),
                Csv(txtPhoneNum.Text),
                Csv(txtEmail.Text),
                Csv(cmbRegion.Text),
                Csv(cmbProvince.Text),
                Csv(cmbMunicipality.Text),
                Csv(txtBarangay.Text),
                Csv(txtStreetName.Text),
                Csv(txtPostalCode.Text)
            }));

            File.AppendAllText(RegistrationFile, sb.ToString(), new UTF8Encoding(true));
        }

        private void ClearForm()
        {
            txtUserName.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            ckbPassword.Checked = false;
            txtLastname.Clear();
            txtFirstname.Clear();
            txtMiddlename.Clear();
            txtPhoneNum.Clear();
            txtEmail.Clear();
            txtStreetName.Clear();
            txtBarangay.Clear();
            txtPostalCode.Clear();

            cmbRegion.SelectedIndex = -1;
            cmbProvince.Items.Clear();
            cmbMunicipality.Items.Clear();
            cmbProvince.SelectedIndex = -1;
            cmbMunicipality.SelectedIndex = -1;

            txtLastname.Focus();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void RegistrationForm_Load(object sender, EventArgs e)
        {
        }
    }
}

