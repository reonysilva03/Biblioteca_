using System;
using System.Collections.Generic;

namespace Biblioteca
{
    public class Emprestimo
    {
        public int Id { get; set; }
        public Usuario Usuario { get; set; }
        public Livro Livro { get; set; }
        public DateTime DataEmprestimo { get; set; }
        public DateTime DataDevolucaoPrevista { get; set; }
        public DateTime? DataDevolucaoReal { get; set; }

        public Emprestimo(int id, Usuario usuario, Livro livro, DateTime dataEmprestimo, DateTime dataDevolucaoPrevista)
        {
            Id = id;
            Usuario = usuario;
            Livro = livro;
            DataEmprestimo = dataEmprestimo;
            DataDevolucaoPrevista = dataDevolucaoPrevista;
            DataDevolucaoReal = null;
        }

        public void RegistrarEmprestimo(Usuario usuario, Livro livro)
        {
            // Lógica para registrar o empréstimo
            Console.WriteLine($"Empréstimo ID {Id} registrado: Livro '{livro.Nome}' para '{usuario.Nome}' em {DataEmprestimo.ToShortDateString()}.");
        }

        public void RegistrarDevolucao(Livro livro)
        {
            DataDevolucaoReal = DateTime.Now;
            Console.WriteLine($"Devolução do empréstimo ID {Id} registrada para o livro '{livro.Nome}' em {DataDevolucaoReal.Value.ToShortDateString()}.");
        }

        public override string ToString()
        {
            return $"ID: {Id}, Usuário: {Usuario.Nome}, Livro: {Livro.Nome}, Empréstimo: {DataEmprestimo.ToShortDateString()}, Devolução Prevista: {DataDevolucaoPrevista.ToShortDateString()}, Devolução Real: {(DataDevolucaoReal.HasValue ? DataDevolucaoReal.Value.ToShortDateString() : "Pendente")}";
        }
    }
}
