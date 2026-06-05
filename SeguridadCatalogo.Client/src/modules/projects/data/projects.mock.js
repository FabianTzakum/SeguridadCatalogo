export const projectStats = [
    {
        icon: "grid",
        value: "+1,200",
        label: "Proyectos completados"
    },
    {
        icon: "shield",
        value: "100%",
        label: "Soluciones personalizadas"
    },
    {
        icon: "settings",
        value: "24/7",
        label: "Soporte y mantenimiento"
    }
]

export const projectFilters = [
    {
        label: "Todos",
        desktopLabel: "Todos los proyectos",
        value: "all",
        icon: "grid"
    },
    {
        label: "Escuelas",
        desktopLabel: "Educación",
        value: "educacion",
        icon: "home"
    },
    {
        label: "Comercial",
        desktopLabel: "Comercial",
        value: "comercial",
        icon: "package"
    },
    {
        label: "Industrial",
        desktopLabel: "Industrial",
        value: "industrial",
        icon: "wrench"
    },
    {
        label: "Residencial",
        desktopLabel: "Residencial",
        value: "residencial",
        icon: "home"
    },
    {
        label: "Institucional",
        desktopLabel: "Institucional",
        value: "institucional",
        icon: "doorClosed"
    },
    {
        label: "Otros",
        desktopLabel: "Otros",
        value: "otros",
        icon: "list"
    }
]

export const projects = [
    {
        id: 1,
        category: "educacion",
        badge: "Escuelas",
        title: "Escuela Privada Horizonte",
        desktopTitle: "Escuelas",
        image: "https://images.unsplash.com/photo-1596495577886-d920f1fb7238?auto=format&fit=crop&w=1200&q=82",
        text: "Sistema integral para monitoreo de accesos, pasillos y áreas comunes.",
        desktopText: "Sistemas de videovigilancia que protegen a estudiantes, personal e instalaciones, garantizando entornos seguros para el aprendizaje.",
        specs: [
            {
                icon: "camera",
                label: "24 cámaras IP"
            },
            {
                icon: "eye",
                label: "Acceso remoto"
            },
            {
                icon: "package",
                label: "Grabación en la nube"
            }
        ],
        results: [
            {
                value: "70%",
                label: "incidentes"
            },
            {
                value: "60%",
                label: "control operativo"
            }
        ]
    },
    {
        id: 2,
        category: "comercial",
        badge: "Plazas comerciales",
        title: "Centro Comercial Altavista",
        desktopTitle: "Plazas comerciales",
        image: "https://images.unsplash.com/photo-1519567241046-7f570eee3ce6?auto=format&fit=crop&w=1200&q=82",
        text: "Monitoreo inteligente para áreas comunes, estacionamiento y accesos principales.",
        desktopText: "Soluciones escalables que permiten monitorear grandes áreas, controlar accesos y prevenir incidentes para proteger tu inversión.",
        specs: [
            {
                icon: "camera",
                label: "48 cámaras IP"
            },
            {
                icon: "eye",
                label: "Análisis de video"
            },
            {
                icon: "shield",
                label: "Integración con alarmas"
            }
        ],
        results: [
            {
                value: "90%",
                label: "prevención"
            },
            {
                value: "80%",
                label: "tiempos de respuesta"
            }
        ]
    },
    {
        id: 3,
        category: "industrial",
        badge: "Talleres mecánicos",
        title: "Taller Automotriz Profix",
        desktopTitle: "Talleres mecánicos",
        image: "https://images.unsplash.com/photo-1625047509248-ec889cbff17f?auto=format&fit=crop&w=1200&q=82",
        text: "Vigilancia 24/7 para áreas de trabajo, herramientas y vehículos.",
        desktopText: "Vigila tus áreas de trabajo, herramientas y almacenes. Reduce pérdidas y mejora el control operativo de tu negocio.",
        specs: [
            {
                icon: "camera",
                label: "Cámaras con visión nocturna"
            },
            {
                icon: "eye",
                label: "Acceso remoto desde app"
            },
            {
                icon: "package",
                label: "Respaldo de grabaciones"
            }
        ],
        results: [
            {
                value: "75%",
                label: "seguridad"
            },
            {
                value: "60%",
                label: "pérdidas"
            }
        ]
    },
    {
        id: 4,
        category: "residencial",
        badge: "Casas residenciales",
        title: "Residencia Los Robles",
        desktopTitle: "Casas residenciales",
        image: "https://images.unsplash.com/photo-1600585154340-be6161a56a0c?auto=format&fit=crop&w=1200&q=82",
        text: "Sistema discreto y eficiente para proteger lo que más importa.",
        desktopText: "Protege lo que más importa con sistemas discretos y eficientes que te dan tranquilidad en todo momento.",
        specs: [
            {
                icon: "camera",
                label: "6 cámaras IP"
            },
            {
                icon: "shield",
                label: "Detección de movimiento"
            },
            {
                icon: "bell",
                label: "Notificaciones instantáneas"
            }
        ],
        results: [
            {
                value: "80%",
                label: "intrusiones"
            },
            {
                value: "100%",
                label: "tranquilidad"
            }
        ]
    },
    {
        id: 5,
        category: "comercial",
        badge: "Gimnasios",
        title: "Gimnasio PowerFit",
        desktopTitle: "Gimnasios",
        image: "https://images.unsplash.com/photo-1534438327276-14e5300c3a48?auto=format&fit=crop&w=1200&q=82",
        text: "Monitoreo de áreas comunes, accesos y zonas de entrenamiento.",
        desktopText: "Monitorea accesos, áreas comunes y maquinaria. Mayor seguridad para tus clientes y control total de tus instalaciones.",
        specs: [
            {
                icon: "camera",
                label: "Cobertura en áreas amplias"
            },
            {
                icon: "eye",
                label: "Control de accesos"
            },
            {
                icon: "package",
                label: "Respaldo en la nube"
            }
        ],
        results: [
            {
                value: "75%",
                label: "seguridad"
            },
            {
                value: "60%",
                label: "pérdidas"
            }
        ]
    },
    {
        id: 6,
        category: "industrial",
        badge: "Empresas e industrias",
        title: "Industria Textil del Norte",
        desktopTitle: "Empresas e industrias",
        image: "https://images.unsplash.com/photo-1486406146926-c627a92ad1ab?auto=format&fit=crop&w=1200&q=82",
        text: "Solución robusta para monitoreo de planta, almacenes y perímetro.",
        desktopText: "Soluciones robustas para entornos industriales y corporativos que requieren máxima seguridad y continuidad operativa.",
        specs: [
            {
                icon: "camera",
                label: "32 cámaras IP"
            },
            {
                icon: "eye",
                label: "Visión nocturna"
            },
            {
                icon: "settings",
                label: "Monitoreo 24/7"
            }
        ],
        results: [
            {
                value: "85%",
                label: "eficiencia"
            },
            {
                value: "70%",
                label: "incidentes"
            }
        ]
    }
]

export const whyFeatures = [
    {
        icon: "wrench",
        title: "Tecnología de vanguardia",
        text: "Trabajamos con las mejores marcas y equipos de seguridad del mercado."
    },
    {
        icon: "file",
        title: "Diseño a la medida",
        text: "Cada proyecto se adapta a las necesidades específicas de tu espacio y operación."
    },
    {
        icon: "settings",
        title: "Instalación profesional",
        text: "Nuestro equipo certificado asegura una instalación limpia, eficiente y sin interrupciones."
    },
    {
        icon: "shield",
        title: "Soporte y mantenimiento",
        text: "Te acompañamos antes, durante y después de la instalación."
    }
]

export const mobileFeatureItems = [
    {
        icon: "shield",
        title: "Calidad profesional",
        text: "Equipos de las mejores marcas del mercado."
    },
    {
        icon: "settings",
        title: "Monitoreo inteligente",
        text: "Análisis de video y alertas en tiempo real."
    },
    {
        icon: "smartHome",
        title: "Acceso desde cualquier lugar",
        text: "Visualiza y controla desde tu celular, tablet o computadora."
    },
    {
        icon: "shield",
        title: "Seguridad garantizada",
        text: "Protegemos lo que más importa para ti."
    }
]

export const processSteps = [
    {
        icon: "search",
        title: "Análisis",
        text: "Evaluamos tus necesidades y el entorno."
    },
    {
        icon: "file",
        title: "Diseño",
        text: "Propuesta técnica personalizada y cotización."
    },
    {
        icon: "wrench",
        title: "Instalación",
        text: "Implementación profesional y configuración."
    },
    {
        icon: "settings",
        title: "Pruebas",
        text: "Verificamos el correcto funcionamiento del sistema."
    },
    {
        icon: "shield",
        title: "Soporte",
        text: "Acompañamiento continuo y mantenimiento."
    }
]

export const projectFaqs = [
    {
        question: "¿Qué incluye su servicio de videovigilancia?",
        answer: "Incluye análisis del espacio, propuesta técnica, instalación, configuración, pruebas y asesoría para el uso del sistema."
    },
    {
        question: "¿Puedo ver las cámaras desde mi celular?",
        answer: "Sí. Configuramos el acceso remoto para que puedas visualizar tus cámaras desde celular, tablet o computadora."
    },
    {
        question: "¿Qué mantenimiento requieren los sistemas?",
        answer: "Recomendamos revisiones periódicas, limpieza de equipos, actualización de configuración y verificación del almacenamiento."
    },
    {
        question: "¿Ofrecen soporte 24/7?",
        answer: "Podemos ofrecer esquemas de soporte y mantenimiento según el tipo de proyecto y necesidades del cliente."
    },
    {
        question: "¿Trabajan proyectos a nivel nacional?",
        answer: "Sí. Podemos evaluar proyectos residenciales, comerciales, industriales e institucionales."
    }
]