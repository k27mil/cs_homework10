using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cs_homework10
{
    public class Team
    {
        public string Country { get; }
        public int PlayersCount { get; }
        public int Score { get; private set; }

        public Team(string country, int playersCount = 15)
        {
            Country = country;
            PlayersCount = playersCount;
            Score = 0;
        }

        public void AddPoints(int points)
        {
            Score += points;
        }
    }

    public interface IGame
    {
        string Name { get; }
        void Play(List<Team> teams);
    }

    public abstract class BaseGame : IGame
    {
        protected static readonly Random Random = new Random();
        public abstract string Name { get; }
        protected abstract string Description { get; }

        public void Play(List<Team> teams)
        {
            Console.WriteLine($"\nИгра: {Name}");
            Console.WriteLine(Description);

            foreach (Team team in teams)
            {
                int points = Random.Next(1, 11);
                team.AddPoints(points);
                Console.WriteLine($"  Команда {team.Country} ({team.PlayersCount} чел.) заработала {points} балл(ов)");
            }
        }
    }

    public class BeachGame : BaseGame
    {
        public override string Name => "Пляж";
        protected override string Description => "Команды соревнуются на песчаной арене в скорости и ловкости.";
    }

    public class MousetrapGame : BaseGame
    {
        public override string Name => "Мышеловка";
        protected override string Description => "Участники проходят ловушки и стараются не попасться.";
    }

    public class SeaGame : BaseGame
    {
        public override string Name => "Море";
        protected override string Description => "Водные испытания в бассейне шоу.";
    }

    public class FishingGame : BaseGame
    {
        public override string Name => "Рыбалка";
        protected override string Description => "Команды на время вылавливают максимальное количество целей.";
    }

    public class PostmenGame : BaseGame
    {
        public override string Name => "Почтальоны";
        protected override string Description => "Эстафета по доставке посылок через скользкую дистанцию.";
    }

    public class SlideGame : BaseGame
    {
        public override string Name => "Горка";
        protected override string Description => "Финальный подъём на высокую наклонную горку.";
    }

    public class ObstacleCourseGame : BaseGame
    {
        public override string Name => "Полоса препятствий";
        protected override string Description => "Новое испытание: команды преодолевают канатную и водную полосу препятствий.";
    }

    public class BigRacesShow
    {
        private readonly List<Team> _teams = new List<Team>();
        private readonly List<IGame> _games = new List<IGame>();
        private IGame _currentGame;

        public void AddTeam(Team team)
        {
            _teams.Add(team);
        }

        public void AddGame(IGame game)
        {
            _games.Add(game);
        }

        public void SetGame(IGame game)
        {
            _currentGame = game;
        }

        public void PlayCurrentGame()
        {
            if (_currentGame != null)
            {
                _currentGame.Play(_teams);
            }
        }

        public void StartShow()
        {
            Console.WriteLine("Шоу «Большие гонки» начинается");
            Console.WriteLine("Команды-участники:");
            foreach (Team team in _teams)
            {
                Console.WriteLine($" - {team.Country} ({team.PlayersCount} человек)");
            }

            foreach (IGame game in _games)
            {
                SetGame(game);
                PlayCurrentGame();
            }
        }

        public void PrintResults()
        {
            Console.WriteLine("\nИтоговая таблица");
            Team winner = _teams[0];

            foreach (Team team in _teams)
            {
                Console.WriteLine($"{team.Country}: {team.Score} баллов");
                if (team.Score > winner.Score)
                {
                    winner = team;
                }
            }

            Console.WriteLine($"\nПобедитель шоу: {winner.Country} ({winner.Score} баллов)!");
        }
    }

    public class Organizer
    {
        public string Name { get; }

        public Organizer(string name)
        {
            Name = name;
        }

        public void AddGameToShow(BigRacesShow show, IGame game)
        {
            show.AddGame(game);
            Console.WriteLine($"Организатор {Name} добавил игру: «{game.Name}».");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            BigRacesShow show = new BigRacesShow();

            show.AddTeam(new Team("Россия", 15));
            show.AddTeam(new Team("Франция", 15));
            show.AddTeam(new Team("Китай", 15));
            show.AddTeam(new Team("Казахстан", 15));

            Organizer olivier = new Organizer("Оливье Ганьян");
            olivier.AddGameToShow(show, new BeachGame());
            olivier.AddGameToShow(show, new MousetrapGame());
            olivier.AddGameToShow(show, new SeaGame());
            olivier.AddGameToShow(show, new FishingGame());
            olivier.AddGameToShow(show, new PostmenGame());
            olivier.AddGameToShow(show, new SlideGame());

            Console.WriteLine();
            show.StartShow();

            Console.WriteLine("\nНовая игра от организатора");
            IGame customGame = new ObstacleCourseGame();
            Console.WriteLine($"Организатор {olivier.Name} придумал новую игру: «{customGame.Name}»");
            show.SetGame(customGame);
            show.PlayCurrentGame();

            show.PrintResults();

            Console.ReadLine();
        }
    }
}
