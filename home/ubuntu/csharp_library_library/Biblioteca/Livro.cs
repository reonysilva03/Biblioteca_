using System;

namespace Biblioteca
{
    public class Livro
    {
        public string Isbn { get; set; }
        public string Nome { get; set; }
        public string Autor { get; set; }
        public string Status { get; set; } // Ex: "Disponível", "Emprestado"

        public Livro(string isbn, string nome, string autor, string status)
        {
            Isbn = isbn;
            Nome = nome;
            Autor = autor;
            Status = status;
        }

        public bool VerificarDisponibilidade()
        {
            return Status == "Disponível";
        }

        public void AtualizarStatus(string novoStatus)
        {
            Status = novoStatus;
        }

        public override string ToString()
        {
            return $"ISBN: {Isbn}, Título: {Nome}, Autor: {Autor}, Status: {Status}";
        }
    }
}
