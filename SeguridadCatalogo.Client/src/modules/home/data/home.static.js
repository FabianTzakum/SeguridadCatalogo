export const homeHero = {
    description:
        "Instalamos sistemas de videovigilancia y paneles solares con tecnología de última generación.",
    primaryAction: {
        label: "Cotizar instalación",
        href: "/contacto"
    },
    secondaryAction: {
        label: "Ver proyectos",
        href: "/proyectos"
    },
    image:
        "https://images.unsplash.com/photo-1600607687920-4e2a09cf159d?auto=format&fit=crop&w=1600&q=85"
}

export const solutions = [
    {
        id: 1,
        icon: "camera",
        eyebrow: "Seguridad visual",
        title: "Videovigilancia",
        image:
            "https://images.unsplash.com/photo-1557597774-9d273605dfa9?auto=format&fit=crop&w=900&q=80",
        text: "Cámaras, grabadores y soluciones para monitoreo profesional.",
        bullets: [
            "Cámaras IP y análogas",
            "DVR / NVR profesionales",
            "Monitoreo remoto",
            "Soluciones para hogar y negocio"
        ],
        href: "http://127.0.0.1:8000/catalogo?categoria=videovigilancia",
        label: "Ver videovigilancia"
    },
    {
        id: 2,
        icon: "wifi",
        eyebrow: "Conectividad",
        title: "Redes",
        image:
            "https://images.unsplash.com/photo-1558494949-ef010cbdcc31?auto=format&fit=crop&w=900&q=80",
        text: "Switches, routers y conectividad para instalaciones estables.",
        bullets: [
            "Switches administrables",
            "Routers y enlaces",
            "Cableado estructurado",
            "Redes para proyectos profesionales"
        ],
        href: "http://127.0.0.1:8000/catalogo?categoria=redes",
        label: "Ver redes"
    },
    {
        id: 3,
        icon: "shield",
        eyebrow: "Protección activa",
        title: "Alarmas",
        image:
            "https://images.unsplash.com/photo-1558002038-1055907df827?auto=format&fit=crop&w=900&q=80",
        text: "Paneles y sensores para protección residencial o comercial.",
        bullets: [
            "Paneles de alarma",
            "Sensores de movimiento",
            "Contactos magnéticos",
            "Protección para accesos clave"
        ],
        href: "http://127.0.0.1:8000/catalogo?categoria=alarmas",
        label: "Ver alarmas"
    },
    {
        id: 4,
        icon: "grid",
        eyebrow: "Control de acceso",
        title: "Barreras vehiculares",
        image:
            "https://images.unsplash.com/photo-1601584115197-04ecc0da31d7?auto=format&fit=crop&w=900&q=80",
        text: "Control de acceso vehicular para estacionamientos y accesos.",
        bullets: [
            "Barreras automáticas",
            "Control para estacionamientos",
            "Accesos residenciales",
            "Soluciones para flujo vehicular"
        ],
        href: "http://127.0.0.1:8000/catalogo?categoria=barreras-vehiculares",
        label: "Ver barreras"
    }
]

export const benefits = [
    {
        icon: "shield",
        title: "Protección confiable",
        text: "Soluciones diseñadas para cuidar hogares, negocios, accesos y espacios clave."
    },
    {
        icon: "wrench",
        title: "Instalación profesional",
        text: "Trabajamos con orden, precisión y configuración completa de cada sistema."
    },
    {
        icon: "eye",
        title: "Control desde cualquier lugar",
        text: "Visualiza, administra y revisa tus equipos desde tus dispositivos."
    },
    {
        icon: "settings",
        title: "Ahorro inteligente",
        text: "Integramos tecnología y energía solar para optimizar recursos."
    }
]

export const useCases = [
    {
        id: 1,
        icon: "home",
        title: "Hogares",
        image:
            "https://images.unsplash.com/photo-1600585154340-be6161a56a0c?auto=format&fit=crop&w=900&q=80",
        text: "Protege entradas, cocheras, patios y espacios familiares con sistemas discretos y confiables.",
        link: "/contacto"
    },
    {
        id: 2,
        icon: "package",
        title: "Negocios",
        image:
            "https://images.unsplash.com/photo-1519567241046-7f570eee3ce6?auto=format&fit=crop&w=900&q=80",
        text: "Monitorea accesos, almacén, caja, áreas de atención y operación diaria.",
        link: "/contacto"
    },
    {
        id: 3,
        icon: "grid",
        title: "Empresas",
        image:
            "https://images.unsplash.com/photo-1486406146926-c627a92ad1ab?auto=format&fit=crop&w=900&q=80",
        text: "Soluciones robustas para espacios con mayor exigencia operativa y múltiples zonas.",
        link: "/contacto"
    }
]

export const processSteps = [
    {
        title: "Evaluación",
        text: "Analizamos tus necesidades y el espacio donde se instalará la solución."
    },
    {
        title: "Cotización",
        text: "Te presentamos una propuesta clara, personalizada y transparente."
    },
    {
        title: "Instalación",
        text: "Nuestro equipo instala y configura todo de forma profesional."
    },
    {
        title: "Soporte",
        text: "Te acompañamos para que sepas usar tu sistema y resolver dudas."
    }
]

export const testimonials = [
    {
        name: "María G.",
        location: "Mérida, Yucatán",
        avatar:
            "https://images.unsplash.com/photo-1494790108377-be9c29b29330?auto=format&fit=crop&w=160&q=80",
        text: "La instalación quedó limpia y ahora puedo revisar las cámaras desde mi celular. Me explicaron todo con mucha claridad."
    },
    {
        name: "Carlos R.",
        location: "Kanasín, Yucatán",
        avatar:
            "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?auto=format&fit=crop&w=160&q=80",
        text: "Muy profesionales. Nos ayudaron a elegir el sistema correcto para el negocio sin vendernos cosas innecesarias."
    },
    {
        name: "Ana P.",
        location: "Mérida, Yucatán",
        avatar:
            "https://images.unsplash.com/photo-1438761681033-6461ffad8d80?auto=format&fit=crop&w=160&q=80",
        text: "Me gustó que no solo venden equipos, también asesoran. Se siente como una empresa que sí te acompaña."
    }
]

export const trustItems = [
    {
        icon: "shield",
        title: "Garantía",
        text: "en equipos e instalación"
    },
    {
        icon: "wrench",
        title: "Soporte técnico",
        text: "especializado"
    },
    {
        icon: "file",
        title: "Cotización",
        text: "clara y personalizada"
    }
]

export const featuredProducts = [
    {
        id: 1,
        name: "Cámara IP exterior Full HD",
        image:
            "https://images.unsplash.com/photo-1557597774-9d273605dfa9?auto=format&fit=crop&w=900&q=80",
        description: "Ideal para accesos, fachadas, cocheras y áreas exteriores.",
        category: "Videovigilancia",
        href: "http://127.0.0.1:8000/catalogo?categoria=videovigilancia"
    },
    {
        id: 2,
        name: "Kit de vigilancia para negocio",
        image:
            "https://images.unsplash.com/photo-1581092160607-ee22621dd758?auto=format&fit=crop&w=900&q=80",
        description: "Solución completa para monitorear áreas de operación y atención.",
        category: "Videovigilancia",
        href: "http://127.0.0.1:8000/catalogo?categoria=videovigilancia"
    },
    {
        id: 3,
        name: "Switch para red profesional",
        image:
            "https://images.unsplash.com/photo-1558494949-ef010cbdcc31?auto=format&fit=crop&w=900&q=80",
        description: "Conectividad estable para proyectos de seguridad, oficina y operación.",
        category: "Redes",
        href: "http://127.0.0.1:8000/catalogo?categoria=redes"
    },
    {
        id: 4,
        name: "Sistema de alarma residencial",
        image:
            "https://images.unsplash.com/photo-1558002038-1055907df827?auto=format&fit=crop&w=900&q=80",
        description: "Protección para entradas, interiores y puntos críticos.",
        category: "Alarmas",
        href: "http://127.0.0.1:8000/catalogo?categoria=alarmas"
    }
]