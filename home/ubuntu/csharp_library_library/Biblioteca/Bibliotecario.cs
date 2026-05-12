using System;

namespace Biblioteca
{
    public class Bibliotecario
    {
        public int Id { get; set; }
        public string Nome { get; set; }

        public Bibliotecario(int id, string nome)
        {
            Id = id;
            Nome = nome;
        }

        public void RealizarEmprestimo(Usuario usuario, Livro livro, Emprestimo emprestimo)
        {
            if (livro.VerificarDisponibilidade() && !usuario.VerificarPendencias())
            {
                emprestimo.RegistrarEmprestimo(usuario, livro);
                livro.AtualizarStatus("Emprestado");
                Console.WriteLine($"Empréstimo do livro '{livro.Nome}' para o usuário '{usuario.Nome}' realizado com sucesso.");
            }
            else
            {
                Console.WriteLine($"Não foi possível realizar o empréstimo do livro '{livro.Nome}'. Verifique a disponibilidade do livro e as pendências do usuário.");
            }
        }

        public void RealizarDevolucao(Livro livro, Emprestimo emprestimo)
        {
            if (livro.Status == "Emprestado")
            {
                emprestimo.RegistrarDevolucao(livro);
                livro.AtualizarStatus("Disponível");
                Console.WriteLine($"Devolução do livro '{livro.Nome}' realizada com sucesso.");
            }
            else
            {
                Console.WriteLine($"O livro '{livro.Nome}' não está emprestado.");
            }
        }

        public override string ToString()
        {
            return $"ID: {Id}, Nome: {Nome}";
        }
    }
}
