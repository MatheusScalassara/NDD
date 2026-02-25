using Microsoft.AspNetCore.Mvc;
using NDD.Data;
using NDD.Models;
using Microsoft.EntityFrameworkCore;

namespace NDD.Controllers
{
    public class InstituicoesController : Controller
    {
        private readonly AppDbContext _context;

        public InstituicoesController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var empresas = await _context.Empresas.ToListAsync();
            var terceiroSetores = await _context.TerceiroSetores.ToListAsync();
            {
                var Informacoes = (
                    Empresas: empresas.AsEnumerable(),
                    TerceiroSetores: terceiroSetores.AsEnumerable()
                    );
                return View(Informacoes);
            }
        }
        public IActionResult CriarEmpresa() => View();

        [HttpPost]
        public async Task<IActionResult> CriarEmpresa(Empresa empresa)
        {
            if (ModelState.IsValid)
            {
                _context.Empresas.Add(empresa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(empresa);
        }

        public IActionResult EditarEmpresa() => View();

        [HttpPost]
        public async Task<IActionResult> EditarEmpresa(Empresa empresa)
        {
            if (ModelState.IsValid)
            {
                _context.Empresas.Update(empresa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(empresa);
        }

        public IActionResult ExcluirEmpresa() => View();

        [HttpPost]
        public async Task<IActionResult> ExcluirEmpresa(int id)
        {
            var empresa = await _context.Empresas.FindAsync(id);
            if (empresa != null)
            {
                _context.Empresas.Remove(empresa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(empresa);
        }

        public IActionResult CriarTerceiroSetor() => View();

        [HttpPost]
        public async Task<IActionResult> CriarTerceiroSetor(TerceiroSetor terceiroSetor)
        {
            if (ModelState.IsValid)
            {
                _context.TerceiroSetores.Add(terceiroSetor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(terceiroSetor);
        }

        public IActionResult EditarTerceiroSetor() => View();

        [HttpPost]
        public async Task<IActionResult> EditarTerceiroSetor(TerceiroSetor terceiroSetor)
        {
            if (ModelState.IsValid)
            {
                _context.TerceiroSetores.Update(terceiroSetor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(terceiroSetor);
        }

        public IActionResult ExcluirTerceiroSetor() => View();

        [HttpPost]
        public async Task<IActionResult> ExcluirTerceiroSetor(int id)
        {
            var terceiroSetor = await _context.TerceiroSetores.FindAsync(id);
            if (terceiroSetor != null)
            {
                _context.TerceiroSetores.Remove(terceiroSetor);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
