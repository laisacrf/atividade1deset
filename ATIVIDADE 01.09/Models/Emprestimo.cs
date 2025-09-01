using System;

namespace BibliotecaApp.Models
{
    public class Emprestimo
    {
        public Livro LivroEmprestado { get; set; }
        public Usuario Usuario { get; set; }
        public DateTime DataEmprestimo { get; set; }
        public DateTime DataDevolucao { get; set; }

        public void Mostrar()
        {
            Console.WriteLine($"Livro: {LivroEmprestado.Titulo}, Usuário: {Usuario.Nome}, Devolução: {DataDevolucao.ToShortDateString()}");
        }
    }
}
