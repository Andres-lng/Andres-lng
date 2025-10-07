CREATE TABLE Categories (
    CategoryID INT PRIMARY KEY IDENTITY(1,1),
    Description NVARCHAR(50) NOT NULL
);

-- Create Movies Table
CREATE TABLE Movies (
	Id INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(255) NOT NULL,
    Director NVARCHAR(255) NOT NULL,
    DateReleased DATE NOT NULL,
    Description NVARCHAR(MAX) NOT NULL,
    CategoryId INT NOT NULL,
    InTheaters BIT NOT NULL,
    FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryID)
);
-- Insert Predefined Categories
INSERT INTO Categories (Description) VALUES
('Horror'),
('Fantasy'),
('Action'),
('Drama'),
('Science Fiction'),
('Comedy'),
('Thriller'),
('Adventure'),
('Romance'),
('Crime');


INSERT INTO Movies (Title, Director, DateReleased, Description, CategoryId, InTheaters) VALUES
('The Shawshank Redemption', 'Frank Darabont', '1994-09-23', 'Two imprisoned men bond over a number of years, finding solace and eventual redemption through acts of common decency.', 4, 0),
('The Godfather', 'Francis Ford Coppola', '1972-03-24', 'The aging patriarch of an organized crime dynasty transfers control of his clandestine empire to his reluctant son.', 10, 1),
('The Dark Knight', 'Christopher Nolan', '2008-07-18', 'When the menace known as the Joker emerges from his mysterious past, he wreaks havoc and chaos on the people of Gotham.', 3, 0),
('Pulp Fiction', 'Quentin Tarantino', '1994-10-14', 'The lives of two mob hitmen, a boxer, a gangster and his wife, and a pair of diner bandits intertwine in four tales of violence and redemption.', 10, 1),
('The Lord of the Rings: The Return of the King', 'Peter Jackson', '2003-12-17', 'Gandalf and Aragorn lead the World of Men against Sauron''s army to draw his gaze from Frodo and Sam as they approach Mount Doom with the One Ring.', 2, 0),
('Forrest Gump', 'Robert Zemeckis', '1994-07-06', 'The presidencies of Kennedy and Johnson, the Vietnam War, the Watergate scandal and other historical events unfold from the perspective of an Alabama man with an IQ of 75.', 4, 0),
('Inception', 'Christopher Nolan', '2010-07-16', 'A thief who steals corporate secrets through the use of dream-sharing technology is given the inverse task of planting an idea into the mind of a CEO.', 5, 0),
('Fight Club', 'David Fincher', '1999-10-15', 'An insomniac office worker and a devil-may-care soapmaker form an underground fight club that evolves into something much, much more.', 4, 1),
('The Matrix', 'Lana Wachowski, Lilly Wachowski', '1999-03-31', 'A computer hacker learns from mysterious rebels about the true nature of his reality and his role in the war against its controllers.', 5, 0),
('Goodfellas', 'Martin Scorsese', '1990-09-21', 'The story of Henry Hill and his life in the mob, covering his relationship with his wife Karen Hill and his partners in crime.', 10, 0),
('The Silence of the Lambs', 'Jonathan Demme', '1991-02-14', 'A young F.B.I. cadet must confide in an incarcerated and manipulative killer to receive his help on catching another serial killer.', 7, 0),
('Saving Private Ryan', 'Steven Spielberg', '1998-07-24', 'Following the Normandy Landings, a group of U.S. soldiers go behind enemy lines to retrieve a paratrooper whose brothers have been killed in action.', 3, 1),
('Schindler''s List', 'Steven Spielberg', '1993-12-15', 'In German-occupied Poland during World War II, industrialist Oskar Schindler gradually becomes concerned for his Jewish workforce after witnessing their persecution by the Nazis.', 4, 0),
('The Green Mile', 'Frank Darabont', '1999-12-10', 'The lives of guards on Death Row are affected by one of their charges: a black man accused of child murder and rape, yet who has a mysterious gift.', 4, 1),
('Interstellar', 'Christopher Nolan', '2014-11-07', 'A team of explorers travel through a wormhole in space in an attempt to ensure humanity''s survival.', 5, 0),
('Gladiator', 'Ridley Scott', '2000-05-05', 'A former Roman General sets out to exact vengeance against the corrupt emperor who murdered his family and sent him into slavery.', 3, 1),
('The Lion King', 'Roger Allers, Rob Minkoff', '1994-06-24', 'Lion prince Simba and his father are targeted by his bitter uncle, who wants to ascend the throne himself.', 2, 0),
('The Departed', 'Martin Scorsese', '2006-10-06', 'An undercover cop and a mole in the police attempt to identify each other while infiltrating an Irish gang in Boston.', 10, 0),
('The Prestige', 'Christopher Nolan', '2006-10-20', 'After a tragic accident, two stage magicians engage in a battle to create the ultimate illusion while sacrificing everything they have to outwit each other.', 7, 0),
('The Usual Suspects', 'Bryan Singer', '1995-08-16', 'A sole survivor tells of the twisty events leading up to a horrific gun battle on a boat, which began when five criminals met at a seemingly random police lineup.', 10, 0),
('Se7en', 'David Fincher', '1995-09-22', 'Two detectives, a rookie and a veteran, hunt a serial killer who uses the seven deadly sins as his motives.', 7, 1),
('Braveheart', 'Mel Gibson', '1995-05-24', 'Scottish warrior William Wallace leads his countrymen in a rebellion to free his homeland from the tyranny of King Edward I of England.', 3, 0),
('The Pianist', 'Roman Polanski', '2002-09-25', 'A Polish Jewish musician struggles to survive the destruction of the Warsaw ghetto of World War II.', 4, 0)