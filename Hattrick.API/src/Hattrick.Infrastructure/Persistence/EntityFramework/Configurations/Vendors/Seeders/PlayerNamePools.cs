using Hattrick.Domain.Players;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors.Seeders;

public class PlayerNamePools
{
    public static readonly string[] FirstNames =
    [
        "Alex", "Kai", "Noah", "Milan", "Eren", "Theo", "Luca", "Matteo", "Ivan",
        "Hugo", "Oliver", "Elias", "Rayan", "Leo", "Julian", "Sami", "Dario",
        "Marco", "Raul", "Felix", "Damian", "Roman", "Isak", "Nico", "Gabriel",
        "Ruben", "Omar", "Karim", "Hakim", "Enzo", "Jonas", "Adrian",
        "Sergio", "Javier", "Pablo", "Diego", "Andres", "Luis", "Carlos",
        "Fernando", "Jorge", "Miguel", "Rafael", "Santiago", "Alvaro", "Cesar",
        "Hassan", "Youssef", "Oussama", "Ibrahim", "Amine", "Tariq", "Zayd",
        "Arjun", "Ravi", "Vikram", "Anil", "Sanjay", "Rajesh", "Karan", "Amit",
        "Liam", "Ethan", "Mason", "Logan", "Lucas", "Jackson", "Aiden",
        "Oliver", "Jacob", "Elijah", "James", "Benjamin", "Carter", "Henry",
        "Sebastian", "Jack", "Owen", "Samuel", "Matthew", "Joseph", "Levi",
        "Wyatt", "David", "John", "Luke", "Asher", "Julian", "Grayson",
        "Leo", "Jayden", "Gabriel", "Isaac", "Lincoln", "Anthony", "Hudson",
        "Dylan", "Ezra", "Thomas", "Charles", "Christopher", "Jaxon", "Maverick",
        "Josiah", "Isaiah", "Andrew", "Elias", "Joshua", "Nathan", "Caleb", "Ryan",
        "Adrian", "Miles", "Eli", "Nolan", "Christian", "Aaron", "Cameron",
        "Ezekiel", "Colton", "Luca", "Landon", "Hunter", "Jonathan", "Santiago", "Axel",
        "Easton", "Cooper", "Jeremiah", "Angel", "Roman", "Connor", "Jameson",
        "Robert", "Greyson", "Jordan", "Ian", "Carson", "Jaxson", "Leonardo",
        "Nicholas", "Dominic", "Austin", "Everett", "Brooks", "Xavier", "Kai",
        "Jose", "Parker", "Adam", "Jace", "Wesley", "Kayden", "Silas", "Bennett",
        "Declan", "Waylon", "Weston", "Evan", "Emmett", "Micah", "Ryder", "Beau",
        "Damian", "Brayden", "Gael", "Rowan", "Harrison", "Bryson", "Sawyer", "Amir", 
    ];

    public static readonly string[] LastNames =
    [
        "Silva", "Costa", "Rossi", "Moretti", "Schmidt", "Keller", "Lopez",
        "Fernandez", "Nielsen", "Demir", "Aydin", "Ivanov", "Petrov",
        "Kovac", "Torres", "Marquez", "Santos", "Lima", "Vieira",
        "Carvalho", "Pereira", "Gonzales", "Morales", "Bamba", "Diallo",
        "Traore", "Kamara", "Fofana", "Diop", "Okafor", "Chukwu", "Mensah",
        "Boateng", "Mensah", "Owusu", "Abebe", "Bekele", "Tadesse", "Kebede",
        "Hassan", "Mohamed", "Ali", "Youssef", "Hussein", "Ibrahim", "Said",
        "Khan", "Singh", "Patel", "Sharma", "Gupta", "Das", "Chatterjee",
        "Messi", "Ronaldo", "Neymar", "Mbappe", "Lewandowski", "Salah",
        "Kane", "De Bruyne", "Modric", "Griezmann", "Hazard", "Aubameyang",
        "Drogba", "Toure", "Essien", "Mane", "Firmino", "Sterling",
        "Ziyech", "Mahrez", "Sancho", "Rashford", "Foden", "Grealish",
        "Jadon", "Bukayo", "Phil", "Trent", "Alphonso", "Jonathan", "Callum",
        "Mason", "Declan", "Eric", "Rodri", "Koke", "Saul", "Isco", "Asensio",
        "Lucas", "Theo", "Hugo", "Raphael", "Presnel", "Dayot", "Tanguy",
        "Eduardo", "Ferran", "Pau", "Clement", "Wissam", "Nabil", "Adil",
        "Youssef", "Riyad", "Karim", "Hakim","Nordin", "Amine", "Sofiane",
        "Ibrahim", "Anwar", "Zakaria", "Yacine", "Rachid", "Mehdi", "Said",
        "Omar", "Tariq", "Zayd", "Arjun", "Ravi", "Vikram", "Anil", "Sanjay",
        "Rajesh", "Karan", "Amit",
    ];

    public static readonly PreferredFoot[] FeetOptions =
    [
        PreferredFoot.Right,
        PreferredFoot.Left,
        PreferredFoot.Both
    ];

    public static readonly PlayerPosition[] DefenderPositions =
    [
        PlayerPosition.CB,
        PlayerPosition.LB,
        PlayerPosition.RB,
        PlayerPosition.LWB,
        PlayerPosition.RWB, 
        PlayerPosition.GK
    ];

    public static readonly PlayerPosition[] MidfieldPositions =
    [
        PlayerPosition.CM,
        PlayerPosition.CDM,
        PlayerPosition.LM,
        PlayerPosition.RM,
        PlayerPosition.CAM
    ];
    
    public static readonly PlayerPosition[] ForwardPositions =
    [
        PlayerPosition.ST,
        PlayerPosition.LW,
        PlayerPosition.RW,
        PlayerPosition.CF,
        PlayerPosition.LF,
        PlayerPosition.RF
    ];
}