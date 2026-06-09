using Microsoft.AspNetCore.Mvc;
using BoletimNotas.Models;
using System.Collections.Generic;

namespace BoletimNotas.Controllers
{
    public class BoletimController : Controller
    {
        public IActionResult Index()
        {
            // Criando uma lista de alunos com diferentes cenários de notas
            var students = new List<Student>
            {
                new Student { Id = 1, Name = "Ana Beatriz Silva", Grade1 = 8.5, Grade2 = 7.5 },
                new Student { Id = 2, Name = "Carlos Eduardo Souza", Grade1 = 5.0, Grade2 = 4.5 },
                new Student { Id = 3, Name = "Bruna Lima Ferreira", Grade1 = 3.0, Grade2 = 2.0 },
                new Student { Id = 4, Name = "Diego Dos Santos", Grade1 = 9.0, Grade2 = 10.0 }
            };

            return View(students);
        }
    }
}