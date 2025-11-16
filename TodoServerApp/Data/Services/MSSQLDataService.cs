using Microsoft.EntityFrameworkCore;
using TodoServerApp.Data.InterFaces;

namespace TodoServerApp.Data.Services
{
	public class MSSQLDataService(ApplicationDbContext context) : IDataService
	{
		public async Task<IEnumerable<TaskItem>> GetAllAsync()
		{
			return await context.TaskItems.ToListAsync();
		}

		public async Task SaveAsync(TaskItem taskItem)
		{
			if (taskItem.Id == 0) // Новая задача
			{
				taskItem.CreatedDate = DateTime.Now;
				await context.TaskItems.AddAsync(taskItem);
			}
			else // Существующая задача
			{
				context.TaskItems.Update(taskItem);
			}

			await context.SaveChangesAsync();
		}

		public async Task<TaskItem> GetTaskAsync(int id)
		{
			return await context.TaskItems.FirstAsync(x => x.Id == id);
		}

		public async Task DeleteAsync(int id)
		{
			var taskItem = await context.TaskItems.FirstAsync(x => x.Id == id);
			context.TaskItems.Remove(taskItem);
			await context.SaveChangesAsync();
		}

		public Task<IEnumerable<TaskItem>> GetTaskItemsAsync()
		{
			throw new NotImplementedException();
		}
	}
}
