namespace PautaKanbanTp4.Model;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string? Email { get; set; }

    public Usuario(string nome, string? email)
    {
        Nome = nome;
        Email = email;
    }

    public Usuario()
    {
    }
}