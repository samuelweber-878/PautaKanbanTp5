using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PautaKanbanTp5.Services;
using PautaKanbanTp5.Model;
namespace PautaKanbanTp5.Pages.Usuario;

public class IndexModel : PageModel
{
    private readonly UsuarioService _usuarioService;
    public List<Model.Usuario> Usuarios { get; set; } = new();
    
    public IndexModel(UsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }
    
    public async Task OnGetAsync()
    {
        Usuarios = await _usuarioService.ListarUsuariosAsync();
    }
    
    public async Task<IActionResult> OnPostRemoverAsync(int id)
    {
        try
        {
            await _usuarioService.RemoverUsuarioAsync(id);
            TempData["MensagemTipo"] = "Usuário removido";
            TempData["MensagemTipo"] = "success";
        }
        catch (ErroNegocio ex)
        {
            TempData["Mensagem"] = ex.Message;
            TempData["MensagemTipo"] = "danger";
        }

        return RedirectToPage();
    }
}