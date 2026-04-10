using System;
using System.Collections.Generic;

namespace Cine.Models;

public partial class Pelicula
{
    public int id_pelicula { get; set; }

    public string nombre { get; set; } = null!;

    public int duracion { get; set; }

    public string estado { get; set; } = null!;

    public virtual ICollection<pelicula_salacine> pelicula_salacines { get; set; } = new List<pelicula_salacine>();
}
