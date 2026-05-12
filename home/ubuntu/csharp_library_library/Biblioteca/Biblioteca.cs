using System.Collections.Generic;
using System.Linq;

namespace Biblioteca
{
    public class Biblioteca
    {
        public List<Usuario> Usuarios { get; set; }
        public List<Livro> Livros { get; set; }
        public List<Emprestimo> Emprestimos { get; set; }

        public Biblioteca()
        {
            Usuarios = new List<Usuario>();
            Livros = new List<Livro>();
            Emprestimos = new List<Emprestimo>();
        }

        public Usuario BuscarUsuarioPorId(int id)
        {
            return Usuarios.FirstOrDefault(u => u.Id == id);
        }

        public Livro BuscarLivroPorIsbn(string isbn)
        {
            return Livros.FirstOrDefault(l => l.Isbn == isbn);
        }

        public void AdicionarUsuario(Usuario usuario)
        {
            Usuarios.Add(usuario);
        }

        public void AdicionarLivro(Livro livro)
        {
            Livros.Add(livro);
        }

        public void AdicionarEmprestimo(Emprestimo emprestimo)
        {
            Emprestimos.Add(emprestimo);
        }
    }
}
