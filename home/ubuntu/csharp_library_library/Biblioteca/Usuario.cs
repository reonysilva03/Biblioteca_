using System;

namespace Biblioteca
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }

        public Usuario(int id, string nome, string email)
        {
            Id = id;
            Nome = nome;
            Email = email;
        }

        public bool VerificarPendencias()
        {
            // Lógica para verificar pendências do usuário
            // Por enquanto, retorna sempre false para simplificar
            return false;
        }

        public override string ToString()
        {
            return $"ID: {Id}, Nome: {Nome}, Email: {Email}";
        }
    }
}
