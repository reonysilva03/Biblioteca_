using System;
using System.Collections.Generic;

namespace Biblioteca
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("*** Sistema de Gerenciamento de Biblioteca ***\n");

            // Inicializa a biblioteca
            Biblioteca biblioteca = new Biblioteca();

            // Cria usuários
            Usuario usuario1 = new Usuario(1, "Alice Silva", "alice.silva@email.com");
            Usuario usuario2 = new Usuario(2, "Bruno Costa", "bruno.costa@email.com");
            biblioteca.AdicionarUsuario(usuario1);
            biblioteca.AdicionarUsuario(usuario2);

            // Cria livros
            Livro livro1 = new Livro("978-85-333-0227-3", "A Arte da Guerra", "Sun Tzu", "Disponível");
            Livro livro2 = new Livro("978-0-321-76572-3", "Clean Code", "Robert C. Martin", "Disponível");
            biblioteca.AdicionarLivro(livro1);
            biblioteca.AdicionarLivro(livro2);

            // Cria bibliotecário
            Bibliotecario bibliotecario1 = new Bibliotecario(101, "Carlos Mendes");

            Console.WriteLine("\n--- Usuários Cadastrados ---");
            foreach (var user in biblioteca.Usuarios)
            {
                Console.WriteLine(user);
            }

            Console.WriteLine("\n--- Livros Cadastrados ---");
            foreach (var book in biblioteca.Livros)
            {
                Console.WriteLine(book);
            }

            // Realiza um empréstimo
            Console.WriteLine("\n--- Realizando Empréstimo ---");
            Emprestimo emprestimo1 = new Emprestimo(1, usuario1, livro1, DateTime.Now, DateTime.Now.AddDays(14));
            bibliotecario1.RealizarEmprestimo(usuario1, livro1, emprestimo1);
            biblioteca.AdicionarEmprestimo(emprestimo1);

            Console.WriteLine("\n--- Status dos Livros após Empréstimo ---");
            foreach (var book in biblioteca.Livros)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine("\n--- Empréstimos Registrados ---");
            foreach (var emp in biblioteca.Emprestimos)
            {
                Console.WriteLine(emp);
            }

            // Tenta emprestar um livro indisponível
            Console.WriteLine("\n--- Tentando Emprestar Livro Indisponível ---");
            Emprestimo emprestimo2 = new Emprestimo(2, usuario2, livro1, DateTime.Now, DateTime.Now.AddDays(14));
            bibliotecario1.RealizarEmprestimo(usuario2, livro1, emprestimo2);

            // Realiza uma devolução
            Console.WriteLine("\n--- Realizando Devolução ---");
            bibliotecario1.RealizarDevolucao(livro1, emprestimo1);

            Console.WriteLine("\n--- Status dos Livros após Devolução ---");
            foreach (var book in biblioteca.Livros)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine("\n--- Empréstimos Registrados após Devolução ---");
            foreach (var emp in biblioteca.Emprestimos)
            {
                Console.WriteLine(emp);
            }

            Console.WriteLine("\n*** Fim do Sistema de Gerenciamento de Biblioteca ***");
            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}
