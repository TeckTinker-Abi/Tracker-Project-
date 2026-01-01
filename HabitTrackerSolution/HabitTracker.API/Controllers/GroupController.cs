using HabitTracker.API.Data;
using HabitTracker.API.DTOs;
using HabitTracker.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HabitTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class GroupsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public GroupsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)
                   ?? User.FindFirstValue("sub");
        }

        // 1️⃣ CREATE GROUP
        [HttpPost]
        public async Task<IActionResult> CreateGroup(CreateGroupDto dto)
        {
            var userId = GetUserId();

            var group = new Group
            {
                Name = dto.Name,
                MentorId = userId
            };

            _context.Groups.Add(group);
            await _context.SaveChangesAsync();

            _context.GroupMembers.Add(new GroupMember
            {
                GroupId = group.GroupId,
                UserId = userId,
                IsMentor = true
            });

            await _context.SaveChangesAsync();

            return Ok(new
            {
                group.GroupId,
                group.Name,
                group.MentorId
            });
        }

        // 2️⃣ JOIN GROUP
        [HttpPost("join")]
        public async Task<IActionResult> JoinGroup(JoinGroupDto dto)
        {
            var userId = GetUserId();

            var groupExists = await _context.Groups
                .AnyAsync(g => g.GroupId == dto.GroupId);

            if (!groupExists)
                return BadRequest("Group not found");

            var alreadyJoined = await _context.GroupMembers
                .AnyAsync(m => m.GroupId == dto.GroupId && m.UserId == userId);

            if (alreadyJoined)
                return BadRequest("Already joined");

            _context.GroupMembers.Add(new GroupMember
            {
                GroupId = dto.GroupId,
                UserId = userId,
                IsMentor = false
            });

            await _context.SaveChangesAsync();
            return Ok("Joined group");
        }

        // 3️⃣ ASSIGN HABIT (MENTOR ONLY)
        [HttpPost("{groupId}/habits")]
        public async Task<IActionResult> AssignHabit(
            int groupId,
            AssignGroupHabitDto dto)
        {
            var userId = GetUserId();

            var group = await _context.Groups.FindAsync(groupId);
            if (group == null)
                return NotFound("Group not found");

            if (group.MentorId != userId)
                return Forbid("Only mentor can assign habits");

            var habit = new GroupHabit
            {
                GroupId = groupId,
                Title = dto.Title,
                Description = dto.Description,
                StartDate = dto.StartDate
            };

            _context.GroupHabits.Add(habit);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                habit.GroupHabitId,
                habit.Title,
                habit.Description,
                habit.StartDate
            });
        }

        // 4️⃣ GET GROUP HABITS
        [HttpGet("{groupId}/habits")]
        public async Task<IActionResult> GetGroupHabits(int groupId)
        {
            var habits = await _context.GroupHabits
                .Where(h => h.GroupId == groupId)
                .Select(h => new GroupHabitResponseDto
                {
                    GroupHabitId = h.GroupHabitId,
                    Title = h.Title,
                    Description = h.Description,
                    StartDate = h.StartDate
                })
                .ToListAsync();

            return Ok(habits);
        }
    }
}
