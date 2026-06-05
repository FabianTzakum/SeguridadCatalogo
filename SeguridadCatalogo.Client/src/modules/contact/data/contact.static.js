function createWhatsappUrl(phone, message) {
    const cleanPhone = String(phone ?? "").replace(/\D/g, "")
    const encodedMessage = encodeURIComponent(message)

    return `https://wa.me/${cleanPhone}?text=${encodedMessage}`
}

export const contactHero = {
    eyebrow: "Contáctanos",
    title: "Hablemos de tu seguridad y energía inteligente",
    text:
        "Estamos listos para asesorarte y diseñar la solución ideal para tu hogar, negocio o industria.",
    background:
        "https://images.unsplash.com/photo-1600607687920-4e2a09cf159d?auto=format&fit=crop&w=1600&q=82",
    benefits: [
        {
            icon: "mail",
            title: "Respuesta rápida",
            text: "Te atendemos en el menor tiempo posible."
        },
        {
            icon: "shield",
            title: "Asesoría personalizada",
            text: "Soluciones a la medida de tus necesidades."
        },
        {
            icon: "settings",
            title: "Tecnología confiable",
            text: "Productos de calidad y soporte continuo."
        }
    ]
}

export const contactOptions = [
    {
        value: "",
        label: "Tipo de consulta"
    },
    {
        value: "seguridad",
        label: "Seguridad / Videovigilancia"
    },
    {
        value: "energia-solar",
        label: "Energía solar"
    },
    {
        value: "instalacion",
        label: "Instalación profesional"
    },
    {
        value: "soporte",
        label: "Soporte técnico"
    },
    {
        value: "proyecto",
        label: "Proyecto empresarial"
    }
]

export const directContactItems = [
    {
        icon: "phone",
        title: "Teléfono",
        text: "+52 999 501 5873",
        href: "tel:+529995015873"
    },
    {
        icon: "whatsapp",
        title: "WhatsApp",
        text: "+52 999 501 5873",
        href: createWhatsappUrl(
            "529995015873",
            "Hola, vi su página de productos TVC y me gustaría recibir información y una cotización."
        )
    },
    {
        icon: "mail",
        title: "Correo electrónico",
        text: "ventas@ccmcuentaconmigo.com",
        href: "mailto:ventas@ccmcuentaconmigo.com"
    },
    {
        icon: "shield",
        title: "Horario de atención",
        text: "Lunes a Viernes: 8:00 am – 6:00 pm\nSábado: 9:00 am – 2:00 pm",
        href: null
    },
    {
        icon: "mapPin",
        title: "Ubicación",
        text: "Mérida, Yucatán",
        href: null
    }
]

export const whatsappCta = {
    title: "¿Prefieres hablar directamente?",
    text: "Escríbenos por WhatsApp y recibe atención inmediata.",
    label: "Hablar por WhatsApp",
    href: createWhatsappUrl(
        "529995015873",
        "Hola, vi su página de productos TVC y me gustaría recibir asesoría para elegir una solución de seguridad, videovigilancia o energía solar."
    ),
    image:
        "https://images.unsplash.com/photo-1557597774-9d273605dfa9?auto=format&fit=crop&w=700&q=82"
}

export const companyContactInfo = {
    name: "CCM Cuenta Conmigo",
    shortName: "CCM",
    brandSmallText: "Cuenta",
    brandStrongText: "Conmigo",
    description:
        "En CCM Cuenta Conmigo protegemos hogares, negocios y proyectos con videovigilancia, instalaciones profesionales y soluciones de energía solar."
}

export const socialLinks = [
    {
        key: "facebook",
        label: "Facebook",
        icon: "facebook",
        url: "https://www.facebook.com/tu-pagina"
    },
    {
        key: "instagram",
        label: "Instagram",
        icon: "instagram",
        url: "https://www.instagram.com/tu-cuenta"
    },
    {
        key: "tiktok",
        label: "TikTok",
        icon: "tiktok",
        url: "https://www.tiktok.com/@tu-cuenta"
    },
    {
        key: "youtube",
        label: "YouTube",
        icon: "youtube",
        url: "https://www.youtube.com/@tu-canal"
    }
]
