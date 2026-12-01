using PautaKanbanTp5.Data;
using PautaKanbanTp5.Model;

namespace PautaKanbanTp5.Services;

public class UsuarioService
{
    private readonly Contexto _context;
    
    public UsuarioService(Contexto context)
    {
        _context = context;
    }

    public List<Usuario> ListarUsuarios()
    {
        return _context.Usuarios.ToList();
    }

    public bool CriarUsuario(string nome, string? email)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            return false;
        }
        
        Usuario usuario = new Usuario(nome.Trim(), email?.Trim());
        _context.Add(usuario);
        _context.SaveChanges();
        return true;
    }
    public Usuario? BuscarUsuario(int id)
    {
        return _context.Usuarios.Find(id);
    }
    
    public bool RemoverUsuario(int id)
    {
        Usuario? usuario = BuscarUsuario(id);

        if (usuario == null)
        {
            return false;
        }
        
        List<Tarefa> tarefas = _context.Tarefas
            .Where(t => t.ResponsavelId == id)
            .ToList();

        foreach (Tarefa tarefa in tarefas)
        {
            tarefa.AtribuirPara(null);
        }
        
        _context.Usuarios.Remove(usuario);
        _context.SaveChanges();
        return true;
    }
}