using System;
using BibliotecaApp.Services;

namespace BibliotecaApp.Models
{
    public class Funcionario
    {
        public string Nome { get; set; }
        public string Cargo { get; set; }

        public void RegistrarEmprestimo(Biblioteca biblioteca, Usuario usuario, Livro livro)
        {
            if (!livro.Disponivel)
            {
                Console.WriteLine($"Livro '{livro.Titulo}' não está disponível.");
                return;
            }

            var emprestimo = new Emprestimo
            {
                LivroEmprestado = livro,
                Usuario = usuario,
                DataEmprestimo = DateTime.Now,
                DataDevolucao = DateTime.Now.AddDays(7)
            };

            livro.Disponivel = false;
            usuario.Historico.Add(emprestimo);
            biblioteca.Emprestimos.Add(emprestimo);

            Console.WriteLine($"Livro '{livro.Titulo}' emprestado para {usuario.Nome} por {Nome}");
        }
    }
}
