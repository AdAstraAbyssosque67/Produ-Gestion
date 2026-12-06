namespace Pro_Gest.Entidades;

/// <summary>Rol que determina a qué secciones puede entrar un usuario.</summary>
public enum RolUsuario
{
    /// <summary>Acceso a todas las secciones, incluida la auditoría.</summary>
    Administrador,

    /// <summary>Acceso a las secciones operativas (sin auditoría).</summary>
    Usuario
}
