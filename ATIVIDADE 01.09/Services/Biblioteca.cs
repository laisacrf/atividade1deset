using System.Collections.Generic;
using BibliotecaApp.Models;

namespace BibliotecaApp.Services
{
    public class Biblioteca
    {
        private List<Livro> catalogo = new List<Livro>();
        private List<Usuario> usuarios = new List<Usuario>();
        private List<Funcionario> funcionarios = new List<Funcionario>();
        public List<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();

        public void AdicionarLivro(Livro livro) => catalogo.Add(livro);
        public void RegistrarUsuario(Usuario usuario) => usuarios.Add(usuario);
        public void ContratarFuncionario(Funcionario funcionario) => funcionarios.Add(funcionario);

        public void MostrarCatalogo()
        {
            foreach (var livro in catalogo)
                livro.Exibir();
        }
    }
}
