// API'en kører i sit eget repo. Skift URL'en når API'en deployes.
const API_URL = "http://localhost:5187/api";

Vue.createApp({
    data() {
        return {
            page: "loading",   // loading | landing | register | profile | notFound | error
            origin: window.location.origin,
            requestedName: "",

            // Landing
            playerCount: null,
            recentPilots: [],
            totalHits: 0,

            // Registrering
            trucks: [],
            form: { username: "", email: "", truckName: "" },
            saving: false,

            // Profil
            player: null,

            errors: {},        // fejl pr. felt
            error: ""          // generel fejl
        };
    },

    async mounted() {
        // "/magictouch" -> "magictouch",  "/" -> ""
        const path = decodeURIComponent(window.location.pathname.replace(/^\/+|\/+$/g, ""));

        // Simpel "router" baseret på URL'en
        switch (path.toLowerCase()) {
            case "":
            case "index.html":
                await this.loadLanding();
                break;
            case "register":
                await this.loadTrucks();
                this.page = "register";
                break;
            default:
                await this.loadPlayer(path);   // alt andet er et brugernavn
        }
    },

    methods: {
        // ---------- Landing ----------
        async loadLanding() {
            try {
                const response = await axios.get(`${API_URL}/players`);
                const players = response.data;

                this.playerCount = players.length;
                this.totalHits = players.reduce((sum, p) => sum + p.hitsLanded, 0);
                this.recentPilots = players.slice(-4);   // de 4 nyeste piloter
            } catch {
                // Landing page virker også uden API - tallene bliver bare ikke vist
            }
            this.page = "landing";
        },

        // ---------- Registrering ----------
        async loadTrucks() {
            try {
                const response = await axios.get(`${API_URL}/trucks`);
                this.trucks = response.data;
            } catch {
                this.error = "Kunne ikke hente trucks fra API'en";
            }
        },

        async register() {
            this.errors = {};
            this.error = "";
            this.saving = true;

            try {
                const response = await axios.post(`${API_URL}/players`, this.form);
                // Videre til den nye profil, fx /Magictouch
                window.location.href = "/" + encodeURIComponent(response.data.username);
            } catch (e) {
                this.handleError(e);
            } finally {
                this.saving = false;
            }
        },

        // Oversætter API-fejl til beskeder i formularen
        handleError(e) {
            const data = e.response?.data;

            // 400 fra [ApiController]-validering: { errors: { Username: ["..."] } }
            if (data?.errors) {
                const fields = ["username", "email", "truckname"];
                for (const [key, messages] of Object.entries(data.errors)) {
                    const field = key.toLowerCase().replace(/^\$\.?/, "");
                    if (fields.includes(field)) this.errors[field] = messages[0];
                    else this.error = messages[0];
                }
            }
            // 409 / 400 med en tekstbesked, fx "Brugernavnet er allerede taget"
            else if (typeof data === "string" && data.length > 0) {
                this.error = data;
            }
            else {
                this.error = "Kunne ikke kontakte API'en";
            }
        },

        // ---------- Profil ----------
        async loadPlayer(name) {
            this.requestedName = name;
            try {
                const response = await axios.get(`${API_URL}/players/${encodeURIComponent(name)}`);
                this.player = response.data;
                this.page = "profile";
            } catch (e) {
                if (e.response?.status === 404) {
                    this.page = "notFound";
                } else {
                    this.error = "Kunne ikke hente spilleren fra API'en";
                    this.page = "error";
                }
            }
        },

        // ---------- Hjælpere ----------
        formatNumber(n) {
            return Number(n).toLocaleString("en-US");   // 3891 -> 3,891 som i designet
        },
        formatDate(iso) {
            return new Date(iso).toLocaleDateString("da-DK");
        },
        initials(name) {
            return name.slice(0, 2).toUpperCase();
        }
    }
}).mount("#app");
