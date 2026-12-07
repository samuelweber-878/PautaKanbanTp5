using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PautaKanbanTp5.Data;
using PautaKanbanTp5.Model;
using PautaKanbanTp5.Services;

namespace PautaKanbanTp5.Pages;

public class IndexModel : PageModel
{
    public List<EtapaTarefa> Etapas { get; set; } = new();
    public List<Model.Tarefa> Tarefas { get; set; } = new();
    private readonly PautaService _pautaService;
    
    public async Task OnGetAsync()
    {
        Etapas = _pautaService.ListarEtapas();
        Tarefas = await _pautaService.ListarTarefasAsync();
    }

    public IndexModel(PautaService pautaService)
    {
        _pautaService = pautaService;
    }

    public List<Model.Tarefa> MontarColuna(EtapaTarefa etapa)
    {
        return Tarefas.Where(t => t.Etapa == etapa).ToList();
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

    public async Task<IActionResult> OnPostMoverAsync(int id, EtapaTarefa novaEtapa)
    {
        if (!ModelState.IsValid)
        {
            TempData["Mensagem"] = "Etapa inválida.";
            TempData["MensagemTipo"] = "danger";
            return RedirectToPage();
        }

        try
        {
            await _pautaService.MoverTarefaAsync(id, novaEtapa);
            TempData["Mensagem"] = "Tarefa movida para " + _pautaService.GerarNomeEtapaAcentuado(novaEtapa);
            TempData["MensagemTipo"] = "success";
        }
        catch (ErroNegocio ex)
        {
            TempData["Mensagem"] = ex.Message;
            TempData["MensagemTipo"] = "danger";
        }
        
        return RedirectToPage();
    }
    
    public async Task<IActionResult> OnPostExcluirAsync(int id)
    {
        try
        {
            await _pautaService.ExcluirTarefaAsync(id);
            TempData["Mensagem"] = "Tarefa excluida.";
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
