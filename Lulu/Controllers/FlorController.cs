using Lulu.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lulu.Controllers
{
    public class FlorController : Controller
    {
        public IActionResult Index()
        {
            int id = 1;
            Flor Rosa = new Flor
            {
                Florid = id,
                Nome = "Rosa",
                Tipo = "Flor",
                Especie = "Rosa",
                Aroma = "Doce",
                Tamanho = "Pequena",
                Valor = 10.30 
            };
            Flor Orquidea = new Flor
            {
                Florid = ++id,
                Nome = "Orquídea",
                Tipo = "Flor",
                Especie = "Orquídea",
                Aroma = "Suave",
                Tamanho = "Média",
                Valor = 15.50 
            };
            Flor Lirio = new Flor
            {
                Florid = ++id,
                Nome = "Lírio",
                Tipo = "Flor",
                Especie = "Lírio",
                Aroma = "Fresco",
                Tamanho = "Grande",
                Valor = 20.00 
            };
            Flor Dandelion = new Flor
            {
                Florid = ++id,
                Nome = "Dente-de-leão",
                Tipo = "Flor",
                Especie = "Taraxacum",
                Aroma = "Terroso",
                Tamanho = "Pequena",
                Valor = 5.00 
            };
            Flor LirioAranha = new Flor
            {
                Florid = ++id,
                Nome = "Lírio-aranha",
                Tipo = "Flor",
                Especie = "Hymenocallis",
                Aroma = "Doce e fresco",
                Tamanho = "Média",
                Valor = 18.75 
            };
            Flor FlorMonstrosa = new Flor
            {
                Florid = ++id,
                Nome = "Flor-monstrosa",
                Tipo = "Flor",
                Especie = "Monstera deliciosa",
                Aroma = "Suave e terroso",
                Tamanho = "Grande",
                Valor = 25.00 
            };
            Flor FlorCadaver    = new Flor
            {
                Florid = ++id,
                Nome = "Flor-cadáver",
                Tipo = "Flor",
                Especie = "Amorphophallus titanum",
                Aroma = "Fétido",
                Tamanho = "Muito grande",
                Valor = 30.00 
            };
            Flor FlorSanguinea = new Flor
            {
                Florid = ++id,
                Nome = "Flor-sanguínea",
                Tipo = "Flor",
                Especie = "Asclepias curassavica",
                Aroma = "Doce e levemente picante",
                Tamanho = "Média",
                Valor = 12.50 
            };
            Flor Cravo = new Flor
            {
                Florid = ++id,
                Nome = "Cravo",
                Tipo = "Flor",
                Especie = "Dianthus caryophyllus",
                Aroma = "Doce e picante",
                Tamanho = "Pequena",
                Valor = 8.00 
            };
            Flor Tulipa = new Flor
            {
                Florid = ++id,
                Nome = "Tulipa",
                Tipo = "Flor",
                Especie = "Tulipa gesneriana",
                Aroma = "Suave e fresco",
                Tamanho = "Média",
                Valor = 14.00 
            };

            List<Flor> Flores = new List<Flor>();
            Flores.Add(Rosa);
            Flores.Add(Orquidea);
            Flores.Add(Lirio);
            Flores.Add(Dandelion);
            Flores.Add(LirioAranha);
            Flores.Add(FlorMonstrosa);
            Flores.Add(FlorCadaver);
            Flores.Add(FlorSanguinea);
            Flores.Add(Cravo);
            Flores.Add(Tulipa);





            return View(Flores);
        }
    }
}
