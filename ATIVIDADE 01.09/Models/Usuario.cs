using System;
using System.Collections.Generic;

namespace BibliotecaApp.Models
{
    public class Usuario
    {
        public string Nome { get; set; }
        public int Idade { get; set; }
        public List<Emprestimo> Historico { get; set; } = new List<Emprestimo>();

        public Usuario(string nome, int idade)
        {
            Nome = nome;
            Idade = idade;
        }

        public void MostrarHistorico()
        {
            foreach (var e in Historico)
            {
                Console.WriteLine($"{e.LivroEmprestado.Titulo} - {e.DataEmprestimo.ToShortDateString()}");
            }
        }
    }
}
