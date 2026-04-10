using System;
using System.Collections.Generic;

namespace Cine.Models;

public partial class pelicula_salacine
{
    public int id_pelisala { get; set; }

    public int id_salacine { get; set; }

    public int id_pelicula { get; set; }

    public DateOnly fecha_publicacion { get; set; }

    public DateOnly? fecha_fin { get; set; }

    public virtual Pelicula id_peliculaNavigation { get; set; } = null!;

    public virtual sala_cine id_salacineNavigation { get; set; } = null!;
}
