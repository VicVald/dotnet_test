using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinhaApi.Data;
using MinhaApi.DTOs.User;
using MinhaApi.Models;

namespace MinhaApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsuariosController : ControllerBase
{
    private readonly AppDbContext _context;

    public UsuariosController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/usuarios
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetUsuarios()
    {
        var usuarios = await _context.Users.ToListAsync();
        return usuarios.Select(u => new UserResponseDto
        {
            Id = u.Id ?? 0,
            Name = u.Name,
            Email = u.Email,
            Saldo = u.Saldo
        }).ToList();
    }

    // GET: api/usuarios/5
    [HttpGet("{id}")]
    public async Task<ActionResult<UserResponseDto>> GetUsuario(int id)
    {
        var usuario = await _context.Users.FindAsync(id);

        if (usuario == null)
        {
            return NotFound();
        }

        return new UserResponseDto
        {
            Id = usuario.Id ?? 0,
            Name = usuario.Name,
            Email = usuario.Email,
            Saldo = usuario.Saldo
        };
    }

    // POST: api/usuarios
    [HttpPost]
    public async Task<ActionResult<UserResponseDto>> CreateUsuario(CreateUserDto createUserDto)
    {
        var usuario = new User
        {
            Name = createUserDto.Name,
            Email = createUserDto.Email,
            Password = createUserDto.Password,
            Saldo = createUserDto.Saldo ?? 0
        };

        _context.Users.Add(usuario);
        await _context.SaveChangesAsync();

        var response = new UserResponseDto
        {
            Id = usuario.Id ?? 0,
            Name = usuario.Name,
            Email = usuario.Email,
            Saldo = usuario.Saldo
        };

        return CreatedAtAction("GetUsuario", new { id = usuario.Id }, response);
    }

    // PUT: api/usuarios/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUsuario(int id, User usuario)
    {
        if (id != usuario.Id)
        {
            return BadRequest();
        }

        _context.Entry(usuario).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!UsuarioExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // DELETE: api/usuarios/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUsuario(int id)
    {
        var usuario = await _context.Users.FindAsync(id);
        if (usuario == null)
        {
            return NotFound();
        }

        _context.Users.Remove(usuario);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool UsuarioExists(int id)
    {
        return _context.Users.Any(e => e.Id == id);
    }
}
