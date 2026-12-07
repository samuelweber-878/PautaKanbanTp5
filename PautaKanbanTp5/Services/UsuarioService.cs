using Microsoft.EntityFrameworkCore;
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

    public async Task<List<Usuario>> ListarUsuariosAsync()
    {
        return await _context.Usuarios.ToListAsync();
    }

    public async Task CriarUsuarioAsync(string nome, string? email)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new NomeUsuarioInvalido();
        }
        
        Usuario usuario = new Usuario(nome.Trim(), email?.Trim());
        await _context.AddAsync(usuario);
        await _context.SaveChangesAsync();
    }
    public async Task<Usuario?> BuscarUsuarioAsync(int id)
    {
        return await _context.Usuarios.FindAsync(id);
    }
    
    public async Task RemoverUsuarioAsync(int id)
    {
        Usuario? usuario = await BuscarUsuarioAsync(id);

        if (usuario == null)
        {
            throw new UsuarioNaoEncontrado();
        }
        
        List<Tarefa> tarefas = await _context.Tarefas
            .Where(t => t.ResponsavelId == id)
            .ToListAsync();

        foreach (Tarefa tarefa in tarefas)
        {
            tarefa.AtribuirPara(null);
        }
        
        _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync();
    }
}