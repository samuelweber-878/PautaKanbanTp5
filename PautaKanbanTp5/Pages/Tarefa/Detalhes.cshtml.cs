using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PautaKanbanTp5.Model;
using PautaKanbanTp5.Services;

namespace PautaKanbanTp5.Pages.Tarefa;

public class DetalhesModel : PageModel
{
    public Model.Tarefa? Tarefa { get; set; }
    private readonly PautaService _pautaService;

    public DetalhesModel(PautaService pautaService)
    {
        _pautaService = pautaService;
    }
    
    public async Task<IActionResult> OnGetAsync(int id)
    {
        Tarefa = await _pautaService.BuscarTarefaAsync(id);
        if (Tarefa == null)
        {
            return RedirectToPage("/Index");
        }
        return Page();
    }
    
    public string GerarNomeEtapa(EtapaTarefa etapa)
    {
        return _pautaService.GerarNomeEtapaAcentuado(etapa);
    }
    
    public string GerarNomePrioridade(PrioridadeTarefa prioridade)
    {
        return _pautaService.GerarNomePrioridadeAcentuado(prioridade);
    }

    public string GerarCorPrioridade(PrioridadeTarefa prioridade)
    {
        return _pautaService.GerarCorPrioridade(prioridade);
    }

    public async Task<IActionResult> OnPostExcluirAsync(int id)
    {
        try
        {
            await _pautaService.ExcluirTarefaAsync(id);
            TempData["Mensagem"] = "Tarefa excluída.";
            TempData["MensagemTipo"] = "success";
        }
        catch (ErroNegocio ex)
        {
            TempData["Mensagem"] = ex.Message;
            TempData["MensagemTipo"] = "danger";
        }

        return RedirectToPage("/Index");
    }
}