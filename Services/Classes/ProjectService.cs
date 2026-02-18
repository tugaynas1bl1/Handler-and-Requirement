using AutoMapper;
using Handler_and_Requirement_for_TaskStatus.Data;
using Handler_and_Requirement_for_TaskStatus.DTOs;
using Handler_and_Requirement_for_TaskStatus.DTOs.Project_DTOs;
using Handler_and_Requirement_for_TaskStatus.Models;
using Handler_and_Requirement_for_TaskStatus.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Handler_and_Requirement_for_TaskStatus.Services.Classes;

public class ProjectSevice : IProjectService
{
    private readonly TaskFlowDbContext _context;
    private readonly IMapper _mapper;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProjectSevice(
        TaskFlowDbContext context,
        IMapper mapper,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _mapper = mapper;
        _userManager = userManager;
    }

    public async Task<IEnumerable<ProjectResponseDto>> GetAllForUserAsync(string userId, IList<string> roles)
    {
        IQueryable<Project> query = _context.Projects
                                        .Include(p => p.Tasks);
        if (roles.Contains("Admin")) { }
        else if (roles.Contains("Manager"))
            query = query.Where(p => p.OwnerId == userId || p.Members.Any(m => m.UserId == userId));
        else
            query = query.Where(p => p.Members.Any(m => m.UserId == userId));

        var projects = await query.ToListAsync();

        return _mapper.Map<IEnumerable<ProjectResponseDto>>(projects);
    }
    public async Task<Project?> GetProjectEntityAsync(int id)
    {
        return await _context.Projects
                                .Include(p => p.Tasks)
                                .Include(p => p.Members)
                                .FirstOrDefaultAsync(p => p.Id == id);
    }
    public async Task<ProjectResponseDto?> GetByIdAsync(int id)
    {
        var project = await _context
            .Projects
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project is null) return null;

        return _mapper.Map<ProjectResponseDto>(project);
    }
    public async Task<ProjectResponseDto> CreateAsync(CreateProjectDto createProjectDto, string ownerId)
    {
        var project = _mapper.Map<Project>(createProjectDto);
        project.OwnerId = ownerId;

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        await _context
            .Entry(project)
            .Collection(p => p.Tasks)
            .LoadAsync();

        return _mapper.Map<ProjectResponseDto>(project);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var project = await _context.Projects.FindAsync(id);

        if (project is null) return false;

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<ProjectMemberResponseDto>> GetMembersAsync(int projectId)
    {
        var members = await _context.ProjectMembers
                                    .Include(m => m.User)
                                    .Where(m => m.ProjectId == projectId)
                                    .OrderBy(m => m.CreatedAt)
                                    .ToListAsync();

        return members.Select(m => new ProjectMemberResponseDto
        {
            UserId = m.UserId,
            Email = m.User.Email!,
            FirstName = m.User.FirstName,
            LastName = m.User.LastName,
            JoinedAt = m.CreatedAt,
        });
    }

    public async Task<IEnumerable<AvailableUserDto>> GetAvailableUsersToAddAsync(int projectId)
    {
        var memberUserIds = await _context.ProjectMembers
                                    .Include(m => m.User)
                                    .Where(m => m.ProjectId == projectId)
                                    .Select(m => m.UserId)
                                    .ToListAsync();

        var users = await _context.Users
                                  .Where(u => !memberUserIds.Contains(u.Id))
                                  .OrderBy(u => u.Email)
                                  .Select(u => new AvailableUserDto
                                  {
                                      Id = u.Id,
                                      Email = u.Email!,
                                      FirstName = u.FirstName,
                                      LastName = u.LastName,
                                  })
                                  .ToListAsync();
        return users;
    }

    public async Task<bool> AddMemberAsync(int projectId, string userIdOrEmail)
    {
        var project = await _context.Projects.FindAsync(projectId);

        if (project is null) return false;

        ApplicationUser? user = null;

        if (userIdOrEmail.Contains('@'))
            user = await _userManager.FindByEmailAsync(userIdOrEmail);
        else
            user = await _userManager.FindByIdAsync(userIdOrEmail);

        if (await _context.ProjectMembers.AnyAsync(m => m.ProjectId == projectId && m.UserId == user!.Id))
            return false;

        _context.ProjectMembers.Add(new ProjectMember
        {
            ProjectId = projectId,
            UserId = user!.Id,
            CreatedAt = DateTimeOffset.UtcNow,
        });

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> RemoveMemberAsync(int projectId, string userId)
    {
        var member = await _context.ProjectMembers
                            .FirstOrDefaultAsync(m => m.ProjectId == projectId && m.UserId == userId);
        if (member is null) return false;

        _context.ProjectMembers.Remove(member);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<ProjectResponseDto?> UpdateAsync(int id, UpdateProjectDto updateProjectDto)
    {
        var updatedProject = await _context
                                    .Projects
                                    .Include(p => p.Tasks)
                                    .FirstOrDefaultAsync(p => p.Id == id);

        if (updatedProject is null) return null;

        _mapper.Map(updateProjectDto, updatedProject);

        await _context.SaveChangesAsync();

        return _mapper.Map<ProjectResponseDto>(updatedProject);
    }

}
