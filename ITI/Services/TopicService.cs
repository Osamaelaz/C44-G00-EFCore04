using ITI.Contexts;
using ITI.Models;

namespace ITI.Services
{
    public class TopicService
    {
        private readonly ITIDbContext _context;

        public TopicService(ITIDbContext context)
        {
            _context = context;
        }

        public void AddTopic(Topic topic)
        {
            _context.topics.Add(topic);
            _context.SaveChanges();
        }

        public List<Topic> GetAllTopics()
        {
            return _context.topics.ToList();
        }

        public Topic? GetTopicById(int id)
        {
            return _context.topics.FirstOrDefault(t => t.ID == id);
        }

        public void UpdateTopic(Topic topic)
        {
            _context.topics.Update(topic);
            _context.SaveChanges();
        }

        public void DeleteTopic(int id)
        {
            var topic = _context.topics.Find(id);
            if (topic != null)
            {
                _context.topics.Remove(topic);
                _context.SaveChanges();
            }
        }
    }
}
