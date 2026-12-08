namespace Pro_Gest.Entidades;

// Rol que determina a qué secciones puede entrar un usuario.
public enum RolUsuario
{
    // Acceso a todas las secciones, incluida la auditoría.
    Administrador,

    // Acceso a las secciones operativas (sin auditoría).
    Usuario
}
