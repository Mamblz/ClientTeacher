using ClientTeacher.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ClientTeacher.Services
{
    public class RestClient
    {
        private readonly HttpClient client;

        public RestClient(string uri)
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

            client = new HttpClient(handler)
            {
                BaseAddress = new Uri(uri)
            };
        }

        public async Task<User?> LoginAsync(string email, string password)
        {
            try
            {
                var request = new { Email = email, Password = password };
                var json = JsonConvert.SerializeObject(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("login", content);
                if (!response.IsSuccessStatusCode) return null;

                string responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<User>(responseJson);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в LoginAsync: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Role>> GetRolesAsync()
        {
            try
            {
                var response = await client.GetAsync("roles");
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Role>>(json) ?? new List<Role>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetRolesAsync: {ex.Message}");
                return new List<Role>();
            }
        }

        public async Task<List<Module>> GetModulesByCourseIdAsync(int courseId)
        {
            try
            {
                var allModules = await GetModulesAsync();
                return allModules.Where(m => m.CourseId == courseId).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetModulesByCourseIdAsync: {ex.Message}");
                return new List<Module>();
            }
        }


        public async Task<Role?> GetRoleByIdAsync(int id)
        {
            try
            {
                var response = await client.GetAsync($"roles/{id}");
                if (!response.IsSuccessStatusCode) return null;
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Role>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetRoleByIdAsync: {ex.Message}");
                return null;
            }
        }

        public async Task CreateRoleAsync(Role role)
        {
            try
            {
                var json = JsonConvert.SerializeObject(role);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("roles", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в CreateRoleAsync: {ex.Message}");
            }
        }

        public async Task UpdateRoleAsync(Role role)
        {
            try
            {
                var json = JsonConvert.SerializeObject(role);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PutAsync("roles", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в UpdateRoleAsync: {ex.Message}");
            }
        }

        public async Task DeleteRoleAsync(int id)
        {
            try
            {
                var response = await client.DeleteAsync($"roles/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в DeleteRoleAsync: {ex.Message}");
            }
        }

        public async Task<List<User>> GetUsersAsync()
        {
            try
            {
                var response = await client.GetAsync("users");
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<User>>(json) ?? new List<User>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetUsersAsync: {ex.Message}");
                return new List<User>();
            }
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            try
            {
                var response = await client.GetAsync($"users/{id}");
                if (!response.IsSuccessStatusCode) return null;
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<User>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetUserByIdAsync: {ex.Message}");
                return null;
            }
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            try
            {
                var response = await client.GetAsync($"users/email/{email}");
                if (!response.IsSuccessStatusCode) return null;
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<User>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetUserByEmailAsync: {ex.Message}");
                return null;
            }
        }

        public async Task CreateUserAsync(User user)
        {
            try
            {
                var json = JsonConvert.SerializeObject(user);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("users", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в CreateUserAsync: {ex.Message}");
            }
        }

        public async Task UpdateUserAsync(User user)
        {
            try
            {
                var json = JsonConvert.SerializeObject(user);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PutAsync("users", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в UpdateUserAsync: {ex.Message}");
            }
        }

        public async Task DeleteUserAsync(int id)
        {
            try
            {
                var response = await client.DeleteAsync($"users/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в DeleteUserAsync: {ex.Message}");
            }
        }

        public async Task<List<Group>> GetGroupsAsync()
        {
            try
            {
                var response = await client.GetAsync("groups");
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Group>>(json) ?? new List<Group>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetGroupsAsync: {ex.Message}");
                return new List<Group>();
            }
        }

        public async Task<Group?> GetGroupByIdAsync(int id)
        {
            try
            {
                var response = await client.GetAsync($"groups/{id}");
                if (!response.IsSuccessStatusCode) return null;
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Group>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetGroupByIdAsync: {ex.Message}");
                return null;
            }
        }

        public async Task CreateGroupAsync(Group group)
        {
            try
            {
                var json = JsonConvert.SerializeObject(group);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("groups", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в CreateGroupAsync: {ex.Message}");
            }
        }

        public async Task UpdateGroupAsync(Group group)
        {
            try
            {
                var json = JsonConvert.SerializeObject(group);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PutAsync("groups", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в UpdateGroupAsync: {ex.Message}");
            }
        }

        public async Task DeleteGroupAsync(int id)
        {
            try
            {
                var response = await client.DeleteAsync($"groups/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в DeleteGroupAsync: {ex.Message}");
            }
        }

        public async Task<List<Course>> GetCoursesAsync(bool onlyPublished = false)
        {
            try
            {
                var url = onlyPublished ? "courses?onlyPublished=true" : "courses";
                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Course>>(json) ?? new List<Course>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetCoursesAsync: {ex.Message}");
                return new List<Course>();
            }
        }

        public async Task<Course?> GetCourseByIdAsync(int id)
        {
            try
            {
                var response = await client.GetAsync($"courses/{id}");
                if (!response.IsSuccessStatusCode) return null;
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Course>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetCourseByIdAsync: {ex.Message}");
                return null;
            }
        }

        public async Task CreateCourseAsync(Course course)
        {
            try
            {
                var json = JsonConvert.SerializeObject(course);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("courses", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в CreateCourseAsync: {ex.Message}");
            }
        }

        public async Task UpdateCourseAsync(Course course)
        {
            try
            {
                var json = JsonConvert.SerializeObject(course);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PutAsync("courses", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в UpdateCourseAsync: {ex.Message}");
            }
        }

        public async Task DeleteCourseAsync(int id)
        {
            try
            {
                var response = await client.DeleteAsync($"courses/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в DeleteCourseAsync: {ex.Message}");
            }
        }

        public async Task<List<Module>> GetModulesAsync()
        {
            try
            {
                var response = await client.GetAsync("modules");
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Module>>(json) ?? new List<Module>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetModulesAsync: {ex.Message}");
                return new List<Module>();
            }
        }

        public async Task<Module?> GetModuleByIdAsync(int id)
        {
            try
            {
                var response = await client.GetAsync($"modules/{id}");
                if (!response.IsSuccessStatusCode) return null;
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Module>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetModuleByIdAsync: {ex.Message}");
                return null;
            }
        }

        public async Task CreateModuleAsync(Module module)
        {
            try
            {
                var json = JsonConvert.SerializeObject(module);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("modules", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в CreateModuleAsync: {ex.Message}");
            }
        }

        public async Task UpdateModuleAsync(Module module)
        {
            try
            {
                var json = JsonConvert.SerializeObject(module);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PutAsync("modules", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в UpdateModuleAsync: {ex.Message}");
            }
        }

        public async Task DeleteModuleAsync(int id)
        {
            try
            {
                var response = await client.DeleteAsync($"modules/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в DeleteModuleAsync: {ex.Message}");
            }
        }

        public async Task<List<Lesson>> GetLessonsAsync()
        {
            try
            {
                var response = await client.GetAsync("lessons");
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Lesson>>(json) ?? new List<Lesson>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetLessonsAsync: {ex.Message}");
                return new List<Lesson>();
            }
        }

        public async Task<Lesson?> GetLessonByIdAsync(int id)
        {
            try
            {
                var response = await client.GetAsync($"lessons/{id}");
                if (!response.IsSuccessStatusCode) return null;
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Lesson>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetLessonByIdAsync: {ex.Message}");
                return null;
            }
        }

        public async Task CreateLessonAsync(Lesson lesson)
        {
            try
            {
                var json = JsonConvert.SerializeObject(lesson);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("lessons", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в CreateLessonAsync: {ex.Message}");
            }
        }

        public async Task UpdateLessonAsync(Lesson lesson)
        {
            try
            {
                var json = JsonConvert.SerializeObject(lesson);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PutAsync("lessons", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в UpdateLessonAsync: {ex.Message}");
            }
        }

        public async Task DeleteLessonAsync(int id)
        {
            try
            {
                var response = await client.DeleteAsync($"lessons/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в DeleteLessonAsync: {ex.Message}");
            }
        }

        public async Task<List<Assignment>> GetAssignmentsAsync()
        {
            try
            {
                var response = await client.GetAsync("assignments");
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Assignment>>(json) ?? new List<Assignment>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetAssignmentsAsync: {ex.Message}");
                return new List<Assignment>();
            }
        }

        public async Task<Assignment?> GetAssignmentByIdAsync(int id)
        {
            try
            {
                var response = await client.GetAsync($"assignments/{id}");
                if (!response.IsSuccessStatusCode) return null;
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Assignment>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetAssignmentByIdAsync: {ex.Message}");
                return null;
            }
        }

        public async Task CreateAssignmentAsync(Assignment assignment)
        {
            try
            {
                var json = JsonConvert.SerializeObject(assignment);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("assignments", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в CreateAssignmentAsync: {ex.Message}");
            }
        }

        public async Task UpdateAssignmentAsync(Assignment assignment)
        {
            try
            {
                var json = JsonConvert.SerializeObject(assignment);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PutAsync("assignments", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в UpdateAssignmentAsync: {ex.Message}");
            }
        }

        public async Task DeleteAssignmentAsync(int id)
        {
            try
            {
                var response = await client.DeleteAsync($"assignments/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в DeleteAssignmentAsync: {ex.Message}");
            }
        }

        public async Task<List<Question>> GetQuestionsAsync()
        {
            try
            {
                var response = await client.GetAsync("questions");
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Question>>(json) ?? new List<Question>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetQuestionsAsync: {ex.Message}");
                return new List<Question>();
            }
        }

        public async Task<Question?> GetQuestionByIdAsync(int id)
        {
            try
            {
                var response = await client.GetAsync($"questions/{id}");
                if (!response.IsSuccessStatusCode) return null;
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Question>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetQuestionByIdAsync: {ex.Message}");
                return null;
            }
        }

        public async Task CreateQuestionAsync(Question question)
        {
            try
            {
                var json = JsonConvert.SerializeObject(question);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("questions", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в CreateQuestionAsync: {ex.Message}");
            }
        }

        public async Task UpdateQuestionAsync(Question question)
        {
            try
            {
                var json = JsonConvert.SerializeObject(question);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PutAsync("questions", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в UpdateQuestionAsync: {ex.Message}");
            }
        }

        public async Task DeleteQuestionAsync(int id)
        {
            try
            {
                var response = await client.DeleteAsync($"questions/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в DeleteQuestionAsync: {ex.Message}");
            }
        }

        public async Task<List<AnswerOption>> GetAnswerOptionsAsync()
        {
            try
            {
                var response = await client.GetAsync("answeroptions");
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<AnswerOption>>(json) ?? new List<AnswerOption>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetAnswerOptionsAsync: {ex.Message}");
                return new List<AnswerOption>();
            }
        }

        public async Task<AnswerOption?> GetAnswerOptionByIdAsync(int id)
        {
            try
            {
                var response = await client.GetAsync($"answeroptions/{id}");
                if (!response.IsSuccessStatusCode) return null;
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<AnswerOption>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetAnswerOptionByIdAsync: {ex.Message}");
                return null;
            }
        }

        public async Task CreateAnswerOptionAsync(AnswerOption option)
        {
            try
            {
                var json = JsonConvert.SerializeObject(option);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("answeroptions", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в CreateAnswerOptionAsync: {ex.Message}");
            }
        }

        public async Task UpdateAnswerOptionAsync(AnswerOption option)
        {
            try
            {
                var json = JsonConvert.SerializeObject(option);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PutAsync("answeroptions", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в UpdateAnswerOptionAsync: {ex.Message}");
            }
        }

        public async Task DeleteAnswerOptionAsync(int id)
        {
            try
            {
                var response = await client.DeleteAsync($"answeroptions/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в DeleteAnswerOptionAsync: {ex.Message}");
            }
        }

        public async Task<List<Submission>> GetSubmissionsAsync()
        {
            try
            {
                var response = await client.GetAsync("submissions");
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Submission>>(json) ?? new List<Submission>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetSubmissionsAsync: {ex.Message}");
                return new List<Submission>();
            }
        }

        public async Task<Submission?> GetSubmissionByIdAsync(int id)
        {
            try
            {
                var response = await client.GetAsync($"submissions/{id}");
                if (!response.IsSuccessStatusCode) return null;
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Submission>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetSubmissionByIdAsync: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Submission>> GetSubmissionsByStudentAsync(int studentId)
        {
            try
            {
                var response = await client.GetAsync($"submissions/student/{studentId}");
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Submission>>(json) ?? new List<Submission>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetSubmissionsByStudentAsync: {ex.Message}");
                return new List<Submission>();
            }
        }

        public async Task CreateSubmissionAsync(Submission submission)
        {
            try
            {
                var json = JsonConvert.SerializeObject(submission);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("submissions", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в CreateSubmissionAsync: {ex.Message}");
            }
        }

        public async Task UpdateSubmissionAsync(Submission submission)
        {
            try
            {
                var json = JsonConvert.SerializeObject(submission);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PutAsync("submissions", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в UpdateSubmissionAsync: {ex.Message}");
            }
        }

        public async Task DeleteSubmissionAsync(int id)
        {
            try
            {
                var response = await client.DeleteAsync($"submissions/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в DeleteSubmissionAsync: {ex.Message}");
            }
        }

        public async Task<List<Notification>> GetNotificationsAsync()
        {
            try
            {
                var response = await client.GetAsync("notifications");
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Notification>>(json) ?? new List<Notification>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetNotificationsAsync: {ex.Message}");
                return new List<Notification>();
            }
        }

        public async Task<Notification?> GetNotificationByIdAsync(int id)
        {
            try
            {
                var response = await client.GetAsync($"notifications/{id}");
                if (!response.IsSuccessStatusCode) return null;
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Notification>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetNotificationByIdAsync: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Notification>> GetNotificationsByUserAsync(int userId)
        {
            try
            {
                var response = await client.GetAsync($"notifications/user/{userId}");
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Notification>>(json) ?? new List<Notification>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetNotificationsByUserAsync: {ex.Message}");
                return new List<Notification>();
            }
        }

        public async Task CreateNotificationAsync(Notification notification)
        {
            try
            {
                var json = JsonConvert.SerializeObject(notification);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("notifications", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в CreateNotificationAsync: {ex.Message}");
            }
        }

        public async Task MarkNotificationAsReadAsync(int id)
        {
            try
            {
                var response = await client.PutAsync($"notifications/{id}/read", null);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в MarkNotificationAsReadAsync: {ex.Message}");
            }
        }

        public async Task DeleteNotificationAsync(int id)
        {
            try
            {
                var response = await client.DeleteAsync($"notifications/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в DeleteNotificationAsync: {ex.Message}");
            }
        }

        public async Task<List<Message>> GetConversationAsync(int user1Id, int user2Id)
        {
            try
            {
                var response = await client.GetAsync($"messages/conversation/{user1Id}/{user2Id}");
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Message>>(json) ?? new List<Message>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetConversationAsync: {ex.Message}");
                return new List<Message>();
            }
        }

        public async Task CreateMessageAsync(Message message)
        {
            try
            {
                var json = JsonConvert.SerializeObject(message);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("messages", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в CreateMessageAsync: {ex.Message}");
            }
        }

        public async Task MarkMessageAsReadAsync(int messageId)
        {
            try
            {
                var response = await client.PutAsync($"messages/{messageId}/read", null);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в MarkMessageAsReadAsync: {ex.Message}");
            }
        }

        public async Task<List<LessonProgress>> GetProgressByStudentAsync(int studentId)
        {
            try
            {
                var response = await client.GetAsync($"progress/student/{studentId}");
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<LessonProgress>>(json) ?? new List<LessonProgress>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetProgressByStudentAsync: {ex.Message}");
                return new List<LessonProgress>();
            }
        }

        public async Task<LessonProgress?> GetProgressByStudentAndLessonAsync(int studentId, int lessonId)
        {
            try
            {
                var response = await client.GetAsync($"progress/student/{studentId}/lesson/{lessonId}");
                if (!response.IsSuccessStatusCode) return null;
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<LessonProgress>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetProgressByStudentAndLessonAsync: {ex.Message}");
                return null;
            }
        }

        public async Task CreateOrUpdateProgressAsync(LessonProgress progress)
        {
            try
            {
                var json = JsonConvert.SerializeObject(progress);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("progress", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в CreateOrUpdateProgressAsync: {ex.Message}");
            }
        }

        public async Task<List<Assignment>> GetAssignmentsByCourseIdAsync(int courseId)
        {
            try
            {
                var allAssignments = await GetAssignmentsAsync();
                return allAssignments.Where(a => a.CourseId == courseId).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetAssignmentsByCourseIdAsync: {ex.Message}");
                return new List<Assignment>();
            }
        }
    }
}