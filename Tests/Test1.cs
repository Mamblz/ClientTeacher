using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Linq;
using System.Threading.Tasks;
using ClientTeacher.Models;
using ClientTeacher.Services;
using ClientTeacher.ViewModels;
using Moq;
using Xunit;

namespace ClientTeacher.Tests
{
    internal static class TestHelper
    {

        public static void ResetCurrentUser()
        {
            var field = typeof(MainWindowViewModel).GetField("_currentUser", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
            if (field != null)
                field.SetValue(null, null);
        }
    }


    public class MainPageViewModelTests
    {
        [Fact]
        public void UserInfo_WhenCurrentUserIsNull_ReturnsGuest()
        {
            TestHelper.ResetCurrentUser();
            var vm = new MainPageViewModel();
            Assert.Equal("Гость", vm.UserInfo);
        }
    }

    public class CoursePageViewModelTests
    {
        [Fact]
        public void FilterCourses_WhenSearchTextEmpty_ShowsAll()
        {
            var vm = new CoursePageViewModel();
            var coursesField = typeof(CoursePageViewModel).GetField("_courses", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var courses = new ObservableCollection<CourseWithStats>
            {
                new CourseWithStats { Title = "Python" },
                new CourseWithStats { Title = "Java" }
            };
            coursesField?.SetValue(vm, courses);

            vm.CourseSearchText = "";
            var filterMethod = typeof(CoursePageViewModel).GetMethod("FilterCourses", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            filterMethod?.Invoke(vm, null);

            Assert.Equal(2, vm.FilteredCourses.Count);
        }

        [Fact]
        public void FilterCourses_WhenSearchTextMatches_Filters()
        {
            var vm = new CoursePageViewModel();
            var coursesField = typeof(CoursePageViewModel).GetField("_courses", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var courses = new ObservableCollection<CourseWithStats>
            {
                new CourseWithStats { Title = "Python для начинающих" },
                new CourseWithStats { Title = "Java для профи" }
            };
            coursesField?.SetValue(vm, courses);

            vm.CourseSearchText = "Python";
            var filterMethod = typeof(CoursePageViewModel).GetMethod("FilterCourses", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            filterMethod?.Invoke(vm, null);

            Assert.Single(vm.FilteredCourses);
            Assert.Equal("Python для начинающих", vm.FilteredCourses[0].Title);
        }
    }

    public class StudentsPageViewModelTests
    {
        [Fact]
        public void FilterStudents_WhenSearchTextMatches_FiltersByFullName()
        {
            var vm = new StudentsPageViewModel();
            var studentsField = typeof(StudentsPageViewModel).GetField("_students", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var students = new ObservableCollection<User>
            {
                new User { FullName = "Иванов Иван", Email = "ivan@mail.ru" },
                new User { FullName = "Петров Петр", Email = "petr@mail.ru" }
            };
            studentsField?.SetValue(vm, students);

            vm.SearchText = "Иванов";
            var filterMethod = typeof(StudentsPageViewModel).GetMethod("FilterStudents", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            filterMethod?.Invoke(vm, null);

            Assert.Single(vm.FilteredStudents);
            Assert.Equal("Иванов Иван", vm.FilteredStudents[0].FullName);
        }
    }

    public class LessonsPageViewModelTests
    {

        [Fact]
        public void FilterLessons_WhenSearchTextMatches_Filters()
        {
            var vm = new LessonsPageViewModel();
            var lessonsField = typeof(LessonsPageViewModel).GetField("_lessons", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var lessons = new ObservableCollection<Lesson>
            {
                new Lesson { Title = "Введение в Python" },
                new Lesson { Title = "Условные операторы" }
            };
            lessonsField?.SetValue(vm, lessons);

            vm.LessonSearchText = "Python";
            var filterMethod = typeof(LessonsPageViewModel).GetMethod("FilterLessons", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            filterMethod?.Invoke(vm, null);

            Assert.Single(vm.FilteredLessons);
            Assert.Equal("Введение в Python", vm.FilteredLessons[0].Title);
        }
    }

    public class MessagePageViewModelTests
    {
        [Fact]
        public void FilterChats_WhenSearchTextMatches_FiltersByName()
        {
            var vm = new MessagePageViewModel();
            var chatsField = typeof(MessagePageViewModel).GetField("_chats", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var chats = new ObservableCollection<ChatItem>
            {
                new ChatItem { Name = "Иванов Сергей" },
                new ChatItem { Name = "Петрова Анна" }
            };
            chatsField?.SetValue(vm, chats);

            vm.SearchText = "Иванов";
            var filterMethod = typeof(MessagePageViewModel).GetMethod("FilterChats", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            filterMethod?.Invoke(vm, null);

            Assert.Single(vm.FilteredChats);
            Assert.Equal("Иванов Сергей", vm.FilteredChats[0].Name);
        }

        [Fact]
        public void SelectChat_UpdatesSelectedChat()
        {
            var vm = new MessagePageViewModel();
            var chats = new ObservableCollection<ChatItem>
            {
                new ChatItem { UserId = 1, Name = "User1", IsSelected = false },
                new ChatItem { UserId = 2, Name = "User2", IsSelected = false }
            };
            var chatsField = typeof(MessagePageViewModel).GetField("_chats", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            chatsField?.SetValue(vm, chats);

            var selectMethod = typeof(MessagePageViewModel).GetMethod("SelectChat", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            selectMethod?.Invoke(vm, new object[] { chats[1] });

            Assert.False(chats[0].IsSelected);
            Assert.True(chats[1].IsSelected);
            Assert.Equal(chats[1], vm.SelectedChat);
        }
    }

    public class HelperMethodTests
    {
        [Theory]
        [InlineData("Иван Петров", "ИП")]
        [InlineData("Анна", "АН")]
        [InlineData("", "??")]
        [InlineData(null, "??")]
        public void GetInitials_ReturnsExpected(string fullName, string expected)
        {
            var vm = new MainPageViewModel();
            var method = typeof(MainPageViewModel).GetMethod("GetInitials", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var result = method?.Invoke(vm, new object[] { fullName });
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("success", "✅")]
        [InlineData("warning", "⚠️")]
        [InlineData("error", "❌")]
        [InlineData("info", "📢")]
        [InlineData(null, "📢")]
        public void GetNotificationIcon_ReturnsCorrectIcon(string type, string expected)
        {
            var vm = new MainPageViewModel();
            var method = typeof(MainPageViewModel).GetMethod("GetNotificationIcon", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var result = method?.Invoke(vm, new object[] { type });
            Assert.Equal(expected, result);
        }
    }
}