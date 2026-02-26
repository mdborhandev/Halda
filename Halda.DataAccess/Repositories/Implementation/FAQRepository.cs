using Halda.Core.Models.Learning;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{

    public class FAQRepository : BaseRepository<FAQ, string>, IFAQRepository
    {
        public FAQRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<List<FAQ>> GetAllFAQbyCourseID(string cid)
        {
            return await _dbContext.FAQ.Where(c => c.Course_id == cid && c.IsDelete==false).ToListAsync();
        }
        public async Task<List<FAQ>> GetFAQsByCourseId(string courseId)
        {
            return await _dbContext.FAQ
                                 .Where(f => f.Course_id == courseId && !f.IsDelete)
                                 .ToListAsync();
        }

        // Add or Update FAQ
        public async Task<FAQ> SaveFAQ(FAQ faq)
        {
            var existingFAQ = await _dbContext.FAQ.FindAsync(faq.Id);

            if (existingFAQ != null) // Update existing FAQ
            {
                existingFAQ.Question = faq.Question;
                existingFAQ.Answer = faq.Answer;
                existingFAQ.DateUpdated = DateTime.UtcNow;
                existingFAQ.UpdateByUserId = faq.CreatedByUserId;
            }
            else // Add new FAQ
            {
                faq.DateAdded = DateTime.UtcNow;
                _dbContext.FAQ.Add(faq);
            }

            await _dbContext.SaveChangesAsync();
            return faq;
        }

        public async Task<List<FAQ>> SetId(string demoid,string courseId)
        {
            // Fetch all FAQs with the specified CourseId
            var existingFAQs = await _dbContext.FAQ
                .Where(f => f.Course_id == demoid)
                .ToListAsync();

            // Update each FAQ's Id and Guid with new GUIDs
            foreach (var faq in existingFAQs)
            {
                faq.Course_id = courseId;
              
            }

            // Save changes to the database
            await _dbContext.SaveChangesAsync();

            // Return the updated list of FAQs
            return existingFAQs;
        }



        // Delete FAQ
        public async Task<bool> DeleteFAQ(string id)
        {
            var faq = await _dbContext.FAQ.FindAsync(id);
            if (faq == null) return false;

            faq.IsDelete = true; // Soft delete
            await _dbContext.SaveChangesAsync();
            return true;
        }

    }
}
