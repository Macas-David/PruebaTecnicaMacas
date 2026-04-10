using System;
using System.Collections.Generic;

namespace Cine.Models;

public partial class sala_cine
{
    public int id_sala { get; set; }

    public string? nombre { get; set; }

    public string estado { get; set; } = null!;

    public virtual ICollection<pelicula_salacine> pelicula_salacines { get; set; } = new List<pelicula_salacine>();
}
