namespace KutchSecurityService.Models;

public record Client(string Name, string Logo, string Category, bool Major = false);
public record Service(string Icon, string Title, string Description);
public record Photo(string File, string Caption, string Category);

/// <summary>Static company content, sourced from the Kutch Security Service company profile.</summary>
public static class SiteData
{
    public const string CompanyName = "Kutch Security Service";
    public const string Tagline = "Protection with Integrity";

    public const string Phone1 = "079-48995685";
    public const string Mobile1 = "9909921470";
    public const string Mobile2 = "7574828201";
    public const string Mobile3 = "7574827483";
    // WhatsApp enquiry number (country code + mobile, no + or spaces).
    public const string WhatsAppNumber = "917574828211";
    public const string Email1 = "contact@kutchsecurity.com";
    public const string Email2 = "kutch.gohil@gmail.com";
    public static readonly string[] Address =
    {
        "B-212, Nilkanth Palace, Opp. Seema Hall,",
        "Anandnagar Road, Satellite,",
        "Ahmedabad, Gujarat, India – 380015"
    };

    public static readonly Service[] Services =
    {
        new("shield", "Armed Guards", "Armed gunmen for specialised protection duties where the threat perception is high."),
        new("medal", "Ex-Servicemen Guards", "Armed and unarmed guards retired from defence service, for posts that demand combat experience and higher threat awareness."),
        new("people", "Civilian Guards & Bouncers", "Trained civilian security guards and bouncers for regular premises security and event management."),
        new("binoculars", "Supervisors & Field Officers", "Experienced, veteran security supervisors and field officers providing multi-tier supervision at every site."),
        new("briefcase", "Manpower Services", "Reliable manpower for housekeeping, drivers, peons and other general facility requirements."),
        new("camera", "Technology-Enabled Security", "CCTV monitoring and electronic surveillance solutions that complement manpower-based security, wherever required."),
        new("briefcase", "Office Peon & Support Staff", "Document & dispatch management, pantry & hospitality, workplace upkeep and visitor assistance by background-verified, professionally trained support staff."),
        new("check", "Data Entry Operators", "Data digitization & migration, database & CRM management, spreadsheet & ERP entry (Excel, Google Sheets, Tally, SAP) with verification and quality checks."),
        new("award", "Commercial & Office Housekeeping", "Daily workspace cleaning, washroom & pantry hygiene, glass, facade & floor care, and eco-friendly waste management for offices and commercial premises."),
        new("eye", "Gardening & Landscape Maintenance", "Lawn & turf care, plant & tree maintenance, indoor plant upkeep, and eco-friendly pest control & irrigation support.")
    };

    public static readonly string[] Sectors =
    {
        "Power", "Oil & Gas", "Transportation", "Banking", "Healthcare", "Education", "Manufacturing", "Agriculture & Warehousing", "Hotels & Hospitality", "Telecommunication"
    };

    public static readonly string[] OperationalPoints =
    {
        "Multiple levels of supervision and monitoring to ensure adherence to security protocols",
        "Quick Response Teams (QRTs) and structured emergency-response mechanisms",
        "Professional training and skill-development for discipline, alertness and preparedness",
        "Regular inspections and performance monitoring to maintain consistent standards",
        "Centralised administrative and operational coordination for effective deployment",
        "Incident reporting and escalation mechanisms for timely corrective action",
        "Continuous review of security arrangements as risks and requirements change"
    };

    public static readonly string[] Duties =
    {
        "Prevent theft and pilferage through physical search",
        "Regulate access control by checking and recording entry to installations",
        "Deny unauthorised entry into the premises",
        "Maintain records of all emergency contacts and check disturbances",
        "Raise the fire alarm and take preventive action in case of fire",
        "Initiate incident or observation reports when asked",
        "Record incoming and outgoing traffic and materials",
        "Monitor CCTV and watch the movement of suspicious persons",
        "Maintain proper duty rosters at all duty posts"
    };

    public static readonly (string Label, string Value)[] Registrations =
    {
        ("PSARA Licence No.", "PSA/L/14/GJ/2026/OCT/3/4738"),
        ("ESIC Registration No.", "37-00-004815-000-1018"),
        ("EPFO (PF) Registration No.", "GJ/RJT/44454"),
        ("LIN No.", "1-4317-2433-3"),
        ("GST Registration No.", "24ABFPG6855R1Z2"),
        ("MSME Udyam Registration", "UDYAM-GJ-01-0065106"),
        ("Shops Licence No.", "PII/VEJ/09/0000023"),
        ("ISO 9001:2015", "Quality Management System"),
        ("ISO 45001:2018", "Occupational Health & Safety Management System")
    };

    public static readonly (string Year, double Crore)[] Growth =
    {
        ("2019-20", 15.90), ("2020-21", 16.74), ("2021-22", 18.90), ("2022-23", 17.23),
        ("2023-24", 18.17), ("2024-25", 24.85), ("2025-26", 31.31)
    };

    public static readonly Client[] Clients =
    {
        new("Gujarat Energy Transmission Corporation Limited", "gujarat-energy-transmission-corporation-limited.png", "Power", false),
        new("Gujarat State Electricity Corporation Limited", "gujarat-state-electricity-corporation-limited.png", "Power", false),
        new("Gujarat Urja Vikas Nigam Limited", "gujarat-urja-vikas-nigam-limited.png", "Power", true),
        new("Madhya Gujarat Vij Company Limited", "madhya-gujarat-vij-company-limited.png", "Power", false),
        new("Nuclear Power Corporation of India Limited", "nuclear-power-corporation-of-india-limited.png", "Power", true),
        new("Paschim Gujarat Vij Company Limited", "paschim-gujarat-vij-company-limited.jpg", "Power", false),
        new("Power Grid Corporation of India Limited", "power-grid-corporation-of-india-limited.jpg", "Power", true),
        new("Uttar Gujarat Vij Company Limited", "uttar-gujarat-vij-company-limited.png", "Power", false),
        new("Bharat Petroleum Corporation Limited", "bharat-petroleum-corporation-limited.png", "Oil & Gas", true),
        new("Cairn Energy Limited", "cairn-energy-limited.png", "Oil & Gas", false),
        new("Gujarat State Petroleum Corporation", "gujarat-state-petroleum-corporation.png", "Oil & Gas", true),
        new("Hindustan Petroleum Corporation Limited", "hindustan-petroleum-corporation-limited.jpg", "Oil & Gas", false),
        new("Indian Oil Corporation Limited", "indian-oil-corporation-limited.png", "Oil & Gas", true),
        new("Indian Oil Tanking", "indian-oil-tanking.jpg", "Oil & Gas", false),
        new("Airports Authority of India", "airports-authority-of-india.jpg", "Transportation", true),
        new("Deendayal Port Trust", "deendayal-port-trust.png", "Transportation", true),
        new("Gandhinagar Railway & Urban Development Corporation Limited", "gandhinagar-railway-urban-development-corporation-limited.png", "Transportation", false),
        new("Gujarat Metro Rail Corporation Limited", "gujarat-metro-rail-corporation-limited.jpg", "Transportation", true),
        new("Western Railway", "western-railway.png", "Transportation", false),
        new("State Bank of India", "state-bank-of-india.png", "Banking", true),
        new("Central Government Health Scheme", "central-government-health-scheme.png", "Healthcare", false),
        new("Employees Provident Fund Organisation", "employees-provident-fund-organisation.png", "Healthcare", true),
        new("Employees' State Insurance Corporation", "employees-state-insurance-corporation.png", "Healthcare", true),
        new("Indian Railway Health Service Association", "indian-railway-health-service-association.png", "Healthcare", false),
        new("Central Board of Direct Taxes", "central-board-of-direct-taxes.png", "Education", false),
        new("Industrial Training Institute", "industrial-training-institute.jpg", "Education", false),
        new("Institute of Seismological Research", "institute-of-seismological-research.png", "Education", false),
        new("Kendriya Vidyalaya", "kendriya-vidyalaya.jpg", "Education", false),
        new("Regional Vocational Training Institute", "regional-vocational-training-institute.png", "Education", false),
        new("Stone Artisan Park Training Institute", "stone-artisan-park-training-institute.jpg", "Education", false),
        new("Gujarat Industrial Development Corporation", "gujarat-industrial-development-corporation.jpg", "Manufacturing", true),
        new("Gujarat Mineral Development Corporation", "gujarat-mineral-development-corporation.jpg", "Manufacturing", false),
        new("Gujarat Mineral Research and Development Society", "gujarat-mineral-research-and-development-society.jpg", "Manufacturing", false),
        new("Hindustan Copper Limited", "hindustan-copper-limited.jpg", "Manufacturing", false),
        new("Terratech Chemicals", "terratech-chemicals.jpg", "Manufacturing", false),
        new("Central Warehousing Corporation", "central-warehousing-corporation.png", "Agriculture & Warehousing", false),
        new("Krishak Bharati Cooperative Limited", "krishak-bharati-cooperative-limited.png", "Agriculture & Warehousing", false),
        new("The Leela Group", "the-leela-group.png", "Hotels & Hospitality", false),
        new("All India Radio", "all-india-radio.png", "Telecommunication", false),
        new("Bharat Sanchar Nigam Limited", "bharat-sanchar-nigam-limited.jpg", "Telecommunication", false),
        new("Doordarshan", "doordarshan.jpg", "Telecommunication", false)
    };

    public static readonly (string Key, string Label)[] GalleryCategories =
    {
        ("training", "Training & Drills"),
        ("deploy", "On Duty"),
        ("ceremonial", "Ceremonial"),
        ("parade", "Parades"),
        ("events", "Events"),
        ("office", "Leadership"),
        ("training-center", "Training Center")
    };

    public static readonly Photo[] Gallery =
    {
        new("training-center-1.jpg", "", "training-center"),
        new("training-center-2.jpg", "", "training-center"),
        new("training-center-3.jpg", "", "training-center"),
        new("training-center-4.jpg", "", "training-center"),
        new("training-center-5.jpg", "", "training-center"),
        new("training-center-6.jpg", "", "training-center"),
        new("training-center-7.jpg", "", "training-center"),
        new("training-center-8.jpg", "", "training-center"),
        new("training-center-9.jpg", "", "training-center"),
        new("training-center-10.jpg", "", "training-center"),
        new("ahmedabad-metro-gyaspur-depot.jpg", "Ahmedabad Metro Gyaspur Depot", "deploy"),
        new("ahmedabad-metro-office.jpg", "Ahmedabad Metro Office", "deploy"),
        new("amraiwadi-metro-station.jpg", "Amraiwadi Metro Station", "deploy"),
        new("esic-hospital-bapunagar.jpg", "ESIC Hospital, Bapunagar", "deploy"),
        new("esic-hospital-bapunagar-2.jpg", "ESIC Hospital, Bapunagar 2", "deploy"),
        new("esic-hospital-bapunagar-3.jpg", "ESIC Hospital, Bapunagar 3", "deploy"),
        new("esic-hospital-bapunagar-4.jpg", "ESIC Hospital, Bapunagar 4", "deploy"),
        new("gmdc-bhavan.jpg", "GMDC Bhavan", "deploy"),
        new("gmdc-bhavan-2.jpg", "GMDC Bhavan 2", "deploy"),
        new("gmdc-bhavan-3.jpg", "GMDC Bhavan 3", "deploy"),
        new("gmdc-bhavan-4.jpg", "GMDC Bhavan 4", "deploy"),
        new("gmrc-apparel-park-depot.jpg", "GMRC, Apparel Park Depot", "deploy"),
        new("hotel-leela.jpg", "Hotel Leela", "deploy"),
        new("metro-platform-patrolling.jpg", "Metro Platform Patrolling", "deploy"),
        new("metro-train-checking.jpg", "Metro Train Checking", "deploy"),
        new("nuclear-power-corporation-of-india-ltd-kakrapar.jpg", "Nuclear Power Corporation of India Ltd, Kakrapar", "deploy"),
        new("nuclear-power-corporation-of-india-ltd-kakrapar-2.jpg", "Nuclear Power Corporation of India Ltd, Kakrapar 2", "deploy"),
        new("the-leela-hotel-gandhinagar.jpg", "The Leela Hotel, Gandhinagar", "deploy"),
        new("the-leela-hotel-gandhinagar-2.jpg", "The Leela Hotel, Gandhinagar 2", "deploy"),
        new("vehicle-check.jpg", "Vehicle Check", "deploy"),
        new("vehicle-check-2.jpg", "Vehicle Check 2", "deploy"),
        new("vehicle-check-3.jpg", "Vehicle Check 3", "deploy"),
        new("western-railway-bhavnagar.jpg", "Western Railway, Bhavnagar", "deploy"),
        new("western-railway-bhavnagar-2.jpg", "Western Railway, Bhavnagar 2", "deploy"),
        new("baggage-scanner-training.jpg", "Baggage Scanner Training", "training"),
        new("communication-training.jpg", "Communication Training", "training"),
        new("entry-exit-registration-training.jpg", "Entry Exit Registration Training", "training"),
        new("entry-exit-registration-training-2.jpg", "Entry Exit Registration Training 2", "training"),
        new("fire-fighting-training.jpg", "Fire Fighting Training", "training"),
        new("fresh-recruitment-drive.jpg", "Fresh Recruitment drive", "training"),
        new("hand-held-metal-detector-hhmd-training.jpg", "Hand Held Metal Detector (HHMD) Training", "training"),
        new("training-ground.jpg", "Training Ground", "training"),
        new("mahatma-mandir.jpg", "Mahatma Mandir", "events"),
        new("mahatma-mandir-convention-exhibition-center-gandhinagar.jpg", "Mahatma Mandir Convention & Exhibition Center, Gandhinagar", "events"),
        new("mahatma-mandir-convention-exhibition-center-gandhinagar-2.jpg", "Mahatma Mandir Convention & Exhibition Center, Gandhinagar", "events"),
        new("mahatma-mandir-convention-exhibition-center-gandhinagar-3.jpg", "Mahatma Mandir Convention & Exhibition Center, Gandhinagar 3", "events"),
        new("15-aug-parade.jpg", "15 Aug Parade", "parade"),
        new("office.jpg", "Office", "office"),
        new("training-1.jpg", "Briefing in the training hall", "training"),
        new("training-2.jpg", "Guards on parade during training", "training"),
        new("training-4.jpg", "X-ray baggage scanner training", "training"),
        new("training-9.jpg", "Hands-on scanner practice", "training"),
        new("training-10.jpg", "Operating security screening equipment", "training"),
        new("training-8.jpg", "Fire-extinguisher drill", "training"),
        new("training-7.jpg", "Fire-safety training on site", "training"),
        new("training-6.jpg", "Assembly before a training session", "training"),
        new("training-3.jpg", "Screening procedure demonstration", "training"),
        new("deploy-3.jpg", "Guards deployed at a client facility", "deploy"),
        new("deploy-4.jpg", "Site security team", "deploy"),
        new("deploy-5.jpg", "Guard at post", "deploy"),
        new("deploy-6.jpg", "Alert and in uniform", "deploy"),
        new("deploy-8.jpg", "Guards on a facility floor", "deploy"),
        new("deploy-1.jpg", "Guards at an office campus", "deploy"),
        new("deploy-7.jpg", "Women security personnel", "deploy"),
        new("ceremonial-1.jpg", "Ceremonial guard in full dress", "ceremonial"),
        new("ceremonial-2.jpg", "Guard of honour", "ceremonial"),
        new("ceremonial-5.jpg", "Salute", "ceremonial"),
        new("ceremonial-6.jpg", "Discipline in uniform", "ceremonial"),
        new("ceremonial-4.jpg", "Ceremonial turnout", "ceremonial"),
        new("ceremonial-3.jpg", "Ceremonial guard at the entrance", "ceremonial"),
        new("ceremonial-7.jpg", "Guards with client officials", "ceremonial"),
        new("ceremonial-8.jpg", "Client-site ceremony", "ceremonial"),
        new("parade-1.jpg", "Guard parade on the lawn", "parade"),
        new("parade-2.jpg", "Formation on parade", "parade"),
        new("parade-3.jpg", "Assembly at a client site", "parade"),
        new("parade-4.jpg", "Team formation", "parade"),
        new("parade-5.jpg", "Guards and supervisors", "parade"),
        new("parade-6.jpg", "Inspection formation", "parade"),
        new("events-1.jpg", "National-day celebrations", "events"),
        new("events-2.jpg", "Guard of honour at a ceremony", "events"),
        new("events-4.jpg", "Flag-hoisting ceremony", "events"),
        new("events-5.jpg", "Tricolour and honour guard", "events"),
        new("events-6.jpg", "Guards flanking the flag-hoisting", "events"),
        new("events-7.jpg", "Independence Day celebration", "events"),
        new("events-8.jpg", "Team at the administrative block", "events"),
        new("events-9.jpg", "Flag and guards", "events"),
        new("events-3.jpg", "Ceremonial line-up", "events"),
        new("office-1.jpg", "Director at the KSS office", "office")
    };

    public static readonly string[] HeroSlides =
    {
        "/img/gallery/parade-lawn.jpg", "/img/photos/parade-2.jpg", "/img/photos/deploy-3.jpg", "/img/photos/events-2.jpg"
    };
}
