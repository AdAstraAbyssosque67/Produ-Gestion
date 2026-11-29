# \# Gestión de Productos

# 

# Sistema sencillo de gestión de productos desarrollado como práctica académica de ingeniería de software, construido de forma incremental por fases con apoyo de inteligencia artificial.

# 

# \## Requisitos funcionales

# 

# \- Registrar productos.

# \- Editar productos existentes.

# \- Eliminar productos.

# \- Mostrar los productos en una lista.

# 

# \## Reglas de negocio

# 

# \- El nombre del producto es obligatorio.

# \- El precio debe ser mayor a cero.

# \- El stock puede ser cero, pero nunca negativo.

# \- Todo producto debe tener una categoría existente y válida.

# 

# \## Tecnologías

# 

# \- C# con .NET 10

# \- Windows Forms (`DataGridView`)

# \- Almacenamiento en memoria con `BindingList<T>`

# 

# \## Arquitectura en capas

# 

# ```

# Presentacion  →  Negocio  →  AccesoDatos  →  Entidades

# ```

# 

# | Proyecto | Responsabilidad |

# |---|---|

# | `Pro-Gest.Entidades` | Entidad `Producto` (solo datos) |

# | `Pro-Gest.AccesoDatos` | Repositorio en memoria |

# | `Pro-Gest.Negocio` | Reglas de negocio y validaciones |

# | `Pro-Gest.Presentacion` | Interfaz Windows Forms |

# 

# Cada capa solo referencia a la que tiene a su derecha; `Presentacion` no accede directamente a `AccesoDatos`.

# 

# \## Estructura del repositorio

# 

# ```

# Docs/   Bitácora de interacción con la IA

# src/    Solución y proyectos

# ```

# 

# \## Cómo ejecutarlo

# 

# Requisitos: Windows y .NET 10 SDK.

# 

# 1\. Clona el repositorio.

# 2\. Abre `src/Pro-Gest.slnx` en Visual Studio.

# 3\. Establece `Pro-Gest.Presentacion` como proyecto de inicio y pulsa F5.

# 

# \## Avance por fases

# 

# | Fase | Contenido | Estado |

# |---|---|---|

# | 1 | Estructura n-capas y entidad `Producto` | En curso |

# | 2 | Categorías y validaciones | Pendiente |

# | 3 | Repositorio en memoria | Pendiente |

# | 4 | Lista en `DataGridView` | Pendiente |

# | 5 | Registrar productos | Pendiente |

# | 6 | Editar productos | Pendiente |

# | 7 | Eliminar productos | Pendiente |

# | 8 | Pruebas y cierre | Pendiente |

# 

# Cada fase cerrada se marca con una etiqueta de Git (`fase-1`, `fase-2`, ...). La bitácora de uso de la IA está en \[`Docs/BITACORA.md`](Docs/BITACORA.md).

# 

# \## Autor

# 

# <tu nombre> · <asignatura> · <universidad>

