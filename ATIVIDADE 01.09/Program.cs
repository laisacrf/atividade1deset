using System;
using BibliotecaApp.Models;
using BibliotecaApp.Services;

namespace BibliotecaApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var biblioteca = new Biblioteca();

            var livro1 = new Livro { Titulo = "O Senhor dos Anéis", Autor = "Tolkien", AnoPublicacao = 1954 };
            var livro2 = new Livro { Titulo = "Harry Potter", Autor = "J.K. Rowling", AnoPublicacao = 1997 };
            biblioteca.AdicionarLivro(livro1);
            biblioteca.AdicionarLivro(livro2);

            var usuario1 = new Usuario("Carlos", 21);
            var usuario2 = new Usuario("Ana", 19);
            biblioteca.RegistrarUsuario(usuario1);
            biblioteca.RegistrarUsuario(usuario2);

            var funcionario = new Funcionario { Nome = "João", Cargo = "Atendente" };
            biblioteca.ContratarFuncionario(funcionario);

            funcionario.RegistrarEmprestimo(biblioteca, usuario1, livro1);
            funcionario.RegistrarEmprestimo(biblioteca, usuario2, livro2);

            Console.WriteLine("\n== Histórico de Carlos ==");
            usuario1.MostrarHistorico();

            Console.WriteLine("\n== Empréstimos Registrados ==");
            foreach (var e in biblioteca.Emprestimos)
                e.Mostrar();
        }
    }
}
