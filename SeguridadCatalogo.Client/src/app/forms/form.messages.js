export const formMessages = {
  required: "Este campo es obligatorio.",
  email: "Ingresa un correo electrónico válido.",
  phone: "Ingresa un teléfono válido.",
  minLength: "El valor ingresado es demasiado corto.",
  maxLength: "El valor ingresado es demasiado largo.",
  success: "Información enviada correctamente.",
  error: "No se pudo enviar la información. Intenta nuevamente.",
  unexpected: "Ocurrió un error inesperado."
}

export function getRequiredMessage(field = "campo") {
  return `El ${field} es obligatorio.`
}

export function getMaxLengthMessage(max) {
  return `No debe superar ${max} caracteres.`
}

export function getMinLengthMessage(min) {
  return `Debe tener al menos ${min} caracteres.`
}
