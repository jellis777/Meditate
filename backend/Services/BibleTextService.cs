using Meditate.Api.DTOs.Scripture;
using Meditate.Api.Interfaces;

namespace Meditate.Api.Services;

/// <summary>
/// Service to fetch Bible passage text from an external API or data source.
/// </summary>
public class BibleTextService : IBibleTextService
{
    private readonly ILogger<BibleTextService> _logger;

    public BibleTextService(ILogger<BibleTextService> logger)
    {
        _logger = logger;
    }

    public async Task<List<VerseTextDto>> GetPassageVersesAsync(
        string book,
        int startChapter,
        int? startVerse,
        int? endChapter,
        int? endVerse)
    {
        try
        {
            var seededVerses = GetSeededVerses(book, startChapter, startVerse, endChapter, endVerse);

            if (seededVerses.Count > 0)
            {
                return await Task.FromResult(seededVerses);
            }

            // Provider-specific Bible lookup will live here when you wire a real API.
            // For now this returns a small mock fallback so /api/scripture/today works end-to-end.
            // TODO: Add Bible API settings (base URL, API key) in configuration.
            // TODO: Replace mock fallback with an HTTP call to your Bible provider.

            var mockVerses = BuildMockVerses(
                book,
                startChapter,
                startVerse,
                endChapter,
                endVerse);

            return await Task.FromResult(mockVerses);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching passage text for {Book} {Chapter}:{Verse}", book, startChapter, startVerse);
            return new List<VerseTextDto>();
        }
    }

    private static List<VerseTextDto> GetSeededVerses(
        string book,
        int startChapter,
        int? startVerse,
        int? endChapter,
        int? endVerse)
    {
        var normalizedBook = book.Trim().ToLowerInvariant();

        List<VerseTextDto> seededVerses;

        if (normalizedBook == "genesis" && startChapter == 1)
        {
            seededVerses = BuildSeededVerses("Genesis", 1, new[]
            {
                (1, "In the beginning God created the heaven and the earth."),
                (2, "And the earth was without form, and void; and darkness was upon the face of the deep. And the Spirit of God moved upon the face of the waters."),
                (3, "And God said, Let there be light: and there was light."),
                (4, "And God saw the light, that it was good: and God divided the light from the darkness."),
                (5, "And God called the light Day, and the darkness he called Night. And the evening and the morning were the first day.")
            });

            return FilterByRequestedRange(seededVerses, startVerse, endVerse);
        }

        if (normalizedBook == "psalm" && startChapter == 8)
        {
            seededVerses = BuildSeededVerses("Psalm", 8, new[]
            {
                (1, "O Lord our Lord, how excellent is thy name in all the earth! who hast set thy glory above the heavens."),
                (2, "Out of the mouth of babes and sucklings hast thou ordained strength because of thine enemies, that thou mightest still the enemy and the avenger."),
                (3, "When I consider thy heavens, the work of thy fingers, the moon and the stars, which thou hast ordained;"),
                (4, "What is man, that thou art mindful of him? and the son of man, that thou visitest him?"),
                (5, "For thou hast made him a little lower than the angels, and hast crowned him with glory and honour.")
            });

            return FilterByRequestedRange(seededVerses, startVerse, endVerse);
        }

        if (normalizedBook == "psalm" && startChapter == 1)
        {
            seededVerses = BuildSeededVerses("Psalm", 1, new[]
            {
                (1, "Blessed is the man that walketh not in the counsel of the ungodly, nor standeth in the way of sinners, nor sitteth in the seat of the scornful."),
                (2, "But his delight is in the law of the Lord; and in his law doth he meditate day and night."),
                (3, "And he shall be like a tree planted by the rivers of water, that bringeth forth his fruit in his season; his leaf also shall not wither; and whatsoever he doeth shall prosper."),
                (4, "The ungodly are not so: but are like the chaff which the wind driveth away."),
                (5, "Therefore the ungodly shall not stand in the judgment, nor sinners in the congregation of the righteous."),
                (6, "For the Lord knoweth the way of the righteous: but the way of the ungodly shall perish.")
            });

            return FilterByRequestedRange(seededVerses, startVerse, endVerse);
        }

        if (normalizedBook == "proverbs" && startChapter == 3)
        {
            seededVerses = BuildSeededVerses("Proverbs", 3, new[]
            {
                (1, "My son, forget not my law; but let thine heart keep my commandments:"),
                (2, "For length of days, and long life, and peace, shall they add to thee."),
                (3, "Let not mercy and truth forsake thee: bind them about thy neck; write them upon the table of thine heart:"),
                (4, "So shalt thou find favour and good understanding in the sight of God and man."),
                (5, "Trust in the Lord with all thine heart; and lean not unto thine own understanding."),
                (6, "In all thy ways acknowledge him, and he shall direct thy paths."),
                (7, "Be not wise in thine own eyes: fear the Lord, and depart from evil."),
                (8, "It shall be health to thy navel, and marrow to thy bones."),
                (9, "Honour the Lord with thy substance, and with the firstfruits of all thine increase:"),
                (10, "So shall thy barns be filled with plenty, and thy presses shall burst out with new wine."),
                (11, "My son, despise not the chastening of the Lord; neither be weary of his correction:"),
                (12, "For whom the Lord loveth he correcteth; even as a father the son in whom he delighteth.")
            });

            return FilterByRequestedRange(seededVerses, startVerse, endVerse);
        }

        if (normalizedBook == "john" && startChapter == 1)
        {
            seededVerses = BuildSeededVerses("John", 1, new[]
            {
                (1, "In the beginning was the Word, and the Word was with God, and the Word was God."),
                (2, "The same was in the beginning with God."),
                (3, "All things were made by him; and without him was not any thing made that was made."),
                (4, "In him was life; and the life was the light of men."),
                (5, "And the light shineth in darkness; and the darkness comprehended it not."),
                (14, "And the Word was made flesh, and dwelt among us, and we beheld his glory, the glory as of the only begotten of the Father, full of grace and truth."),
                (16, "And of his fulness have all we received, and grace for grace."),
                (17, "For the law was given by Moses, but grace and truth came by Jesus Christ."),
                (18, "No man hath seen God at any time, the only begotten Son, which is in the bosom of the Father, he hath declared him.")
            });

            return FilterByRequestedRange(seededVerses, startVerse, endVerse);
        }

        if (normalizedBook == "isaiah" && startChapter == 9)
        {
            seededVerses = BuildSeededVerses("Isaiah", 9, new[]
            {
                (2, "The people that walked in darkness have seen a great light: they that dwell in the land of the shadow of death, upon them hath the light shined."),
                (3, "Thou hast multiplied the nation, and not increased the joy: they joy before thee according to the joy in harvest, and as men rejoice when they divide the spoil."),
                (4, "For thou hast broken the yoke of his burden, and the staff of his shoulder, the rod of his oppressor, as in the day of Midian."),
                (5, "For every battle of the warrior is with confused noise, and garments rolled in blood; but this shall be with burning and fuel of fire."),
                (6, "For unto us a child is born, unto us a son is given: and the government shall be upon his shoulder: and his name shall be called Wonderful, Counsellor, The mighty God, The everlasting Father, The Prince of Peace."),
                (7, "Of the increase of his government and peace there shall be no end, upon the throne of David, and upon his kingdom, to order it, and to establish it with judgment and with justice from henceforth even for ever. The zeal of the Lord of hosts will perform this.")
            });

            return FilterByRequestedRange(seededVerses, startVerse, endVerse);
        }

        if (normalizedBook == "psalm" && startChapter == 23)
        {
            seededVerses = BuildSeededVerses("Psalm", 23, new[]
            {
                (1, "The Lord is my shepherd; I shall not want."),
                (2, "He maketh me to lie down in green pastures: he leadeth me beside the still waters."),
                (3, "He restoreth my soul: he leadeth me in the paths of righteousness for his name's sake."),
                (4, "Yea, though I walk through the valley of the shadow of death, I will fear no evil: for thou art with me; thy rod and thy staff they comfort me."),
                (5, "Thou preparest a table before me in the presence of mine enemies: thou anointest my head with oil; my cup runneth over."),
                (6, "Surely goodness and mercy shall follow me all the days of my life: and I will dwell in the house of the Lord for ever.")
            });

            return FilterByRequestedRange(seededVerses, startVerse, endVerse);
        }

        if (normalizedBook == "john" && startChapter == 10)
        {
            seededVerses = BuildSeededVerses("John", 10, new[]
            {
                (1, "Verily, verily, I say unto you, He that entereth not by the door into the sheepfold, but climbeth up some other way, the same is a thief and a robber."),
                (2, "But he that entereth in by the door is the shepherd of the sheep."),
                (3, "To him the porter openeth; and the sheep hear his voice: and he calleth his own sheep by name, and leadeth them out."),
                (4, "And when he putteth forth his own sheep, he goeth before them, and the sheep follow him: for they know his voice."),
                (5, "And a stranger will they not follow, but will flee from him: for they know not the voice of strangers."),
                (10, "The thief cometh not, but for to steal, and to kill, and to destroy: I am come that they might have life, and that they might have it more abundantly."),
                (11, "I am the good shepherd: the good shepherd giveth his life for the sheep."),
                (14, "I am the good shepherd, and know my sheep, and am known of mine.")
            });

            return FilterByRequestedRange(seededVerses, startVerse, endVerse);
        }

        if (normalizedBook == "joshua" && startChapter == 1)
        {
            seededVerses = BuildSeededVerses("Joshua", 1, new[]
            {
                (1, "Now after the death of Moses the servant of the Lord it came to pass, that the Lord spake unto Joshua the son of Nun, Moses' minister, saying,"),
                (5, "There shall not any man be able to stand before thee all the days of thy life: as I was with Moses, so I will be with thee: I will not fail thee, nor forsake thee."),
                (6, "Be strong and of a good courage: for unto this people shalt thou divide for an inheritance the land, which I sware unto their fathers to give them."),
                (7, "Only be thou strong and very courageous, that thou mayest observe to do according to all the law, which Moses my servant commanded thee."),
                (8, "This book of the law shall not depart out of thy mouth; but thou shalt meditate therein day and night."),
                (9, "Have not I commanded thee? Be strong and of a good courage; be not afraid, neither be thou dismayed: for the Lord thy God is with thee whithersoever thou goest.")
            });

            return FilterByRequestedRange(seededVerses, startVerse, endVerse);
        }

        if (normalizedBook == "philippians" && startChapter == 4)
        {
            seededVerses = BuildSeededVerses("Philippians", 4, new[]
            {
                (4, "Rejoice in the Lord alway: and again I say, Rejoice."),
                (5, "Let your moderation be known unto all men. The Lord is at hand."),
                (6, "Be careful for nothing; but in every thing by prayer and supplication with thanksgiving let your requests be made known unto God."),
                (7, "And the peace of God, which passeth all understanding, shall keep your hearts and minds through Christ Jesus."),
                (8, "Finally, brethren, whatsoever things are true, whatsoever things are honest, whatsoever things are just, whatsoever things are pure, whatsoever things are lovely, whatsoever things are of good report."),
                (9, "Those things, which ye have both learned, and received, and heard, and seen in me, do: and the God of peace shall be with you."),
                (13, "I can do all things through Christ which strengtheneth me.")
            });

            return FilterByRequestedRange(seededVerses, startVerse, endVerse);
        }

        if (normalizedBook == "matthew" && startChapter == 6)
        {
            seededVerses = BuildSeededVerses("Matthew", 6, new[]
            {
                (5, "And when thou prayest, thou shalt not be as the hypocrites are: for they love to pray standing in the synagogues and in the corners of the streets, that they may be seen of men."),
                (6, "But thou, when thou prayest, enter into thy closet, and when thou hast shut thy door, pray to thy Father which is in secret."),
                (7, "But when ye pray, use not vain repetitions, as the heathen do."),
                (8, "Be not ye therefore like unto them: for your Father knoweth what things ye have need of, before ye ask him."),
                (9, "After this manner therefore pray ye: Our Father which art in heaven, Hallowed be thy name."),
                (10, "Thy kingdom come. Thy will be done in earth, as it is in heaven."),
                (11, "Give us this day our daily bread."),
                (12, "And forgive us our debts, as we forgive our debtors."),
                (13, "And lead us not into temptation, but deliver us from evil: For thine is the kingdom, and the power, and the glory, for ever. Amen."),
                (14, "For if ye forgive men their trespasses, your heavenly Father will also forgive you:"),
                (15, "But if ye forgive not men their trespasses, neither will your Father forgive your trespasses.")
            });

            return FilterByRequestedRange(seededVerses, startVerse, endVerse);
        }

        if (normalizedBook == "psalm" && startChapter == 103)
        {
            seededVerses = BuildSeededVerses("Psalm", 103, new[]
            {
                (1, "Bless the Lord, O my soul: and all that is within me, bless his holy name."),
                (2, "Bless the Lord, O my soul, and forget not all his benefits:"),
                (3, "Who forgiveth all thine iniquities; who healeth all thy diseases;"),
                (4, "Who redeemeth thy life from destruction; who crowneth thee with lovingkindness and tender mercies;"),
                (5, "Who satisfieth thy mouth with good things; so that thy youth is renewed like the eagle's."),
                (13, "Like as a father pitieth his children, so the Lord pitieth them that fear him."),
                (14, "For he knoweth our frame; he remembereth that we are dust.")
            });

            return FilterByRequestedRange(seededVerses, startVerse, endVerse);
        }

        if (normalizedBook == "john" && startChapter == 20)
        {
            seededVerses = BuildSeededVerses("John", 20, new[]
            {
                (1, "The first day of the week cometh Mary Magdalene early, when it was yet dark, unto the sepulchre, and seeth the stone taken away from the sepulchre."),
                (2, "Then she runneth, and cometh to Simon Peter, and to the other disciple, whom Jesus loved."),
                (3, "Peter therefore went forth, and that other disciple, and came to the sepulchre."),
                (4, "So they ran both together: and the other disciple did outrun Peter, and came first to the sepulchre."),
                (5, "And he stooping down, and looking in, saw the linen clothes lying; yet went he not in."),
                (16, "Jesus saith unto her, Mary. She turned herself, and saith unto him, Rabboni; which is to say, Master."),
                (18, "Mary Magdalene came and told the disciples that she had seen the Lord, and that he had spoken these things unto her.")
            });

            return FilterByRequestedRange(seededVerses, startVerse, endVerse);
        }

        if (normalizedBook == "romans" && startChapter == 8)
        {
            seededVerses = BuildSeededVerses("Romans", 8, new[]
            {
                (31, "What shall we then say to these things? If God be for us, who can be against us?"),
                (32, "He that spared not his own Son, but delivered him up for us all, how shall he not with him also freely give us all things?"),
                (33, "Who shall lay any thing to the charge of God's elect? It is God that justifieth."),
                (34, "Who is he that condemneth? It is Christ that died, yea rather, that is risen again, who is even at the right hand of God, who also maketh intercession for us."),
                (35, "Who shall separate us from the love of Christ? shall tribulation, or distress, or persecution, or famine, or nakedness, or peril, or sword?"),
                (36, "As it is written, For thy sake we are killed all the day long; we are accounted as sheep for the slaughter."),
                (37, "Nay, in all these things we are more than conquerors through him that loved us."),
                (38, "For I am persuaded, that neither death, nor life, nor angels, nor principalities, nor powers, nor things present, nor things to come,"),
                (39, "Nor height, nor depth, nor any other creature, shall be able to separate us from the love of God, which is in Christ Jesus our Lord.")
            });

            return FilterByRequestedRange(seededVerses, startVerse, endVerse);
        }

        if (normalizedBook == "revelation" && startChapter == 21)
        {
            seededVerses = BuildSeededVerses("Revelation", 21, new[]
            {
                (1, "And I saw a new heaven and a new earth: for the first heaven and the first earth were passed away; and there was no more sea."),
                (2, "And I John saw the holy city, new Jerusalem, coming down from God out of heaven, prepared as a bride adorned for her husband."),
                (3, "And I heard a great voice out of heaven saying, Behold, the tabernacle of God is with men, and he will dwell with them."),
                (4, "And God shall wipe away all tears from their eyes; and there shall be no more death, neither sorrow, nor crying, neither shall there be any more pain."),
                (5, "And he that sat upon the throne said, Behold, I make all things new.")
            });

            return FilterByRequestedRange(seededVerses, startVerse, endVerse);
        }

        return new List<VerseTextDto>();
    }

    private static List<VerseTextDto> FilterByRequestedRange(
        List<VerseTextDto> verses,
        int? startVerse,
        int? endVerse)
    {
        if (!startVerse.HasValue && !endVerse.HasValue)
        {
            return verses;
        }

        var first = startVerse ?? verses.Min(verse => verse.VerseNumber);
        var last = endVerse ?? verses.Max(verse => verse.VerseNumber);

        return verses
            .Where(verse => verse.VerseNumber >= first && verse.VerseNumber <= last)
            .ToList();
    }

    private static List<VerseTextDto> BuildSeededVerses(
        string book,
        int chapter,
        IEnumerable<(int VerseNumber, string Text)> verses)
    {
        return verses.Select(verse => new VerseTextDto
        {
            VerseNumber = verse.VerseNumber,
            ReferenceLabel = $"{book} {chapter}:{verse.VerseNumber}",
            Text = verse.Text
        }).ToList();
    }

    private static List<VerseTextDto> BuildMockVerses(
        string book,
        int startChapter,
        int? startVerse,
        int? endChapter,
        int? endVerse)
    {
        var firstVerse = startVerse ?? 1;
        var lastVerse = endVerse ?? firstVerse + 2;

        if (endChapter.HasValue && endChapter.Value != startChapter)
        {
            lastVerse = 3;
        }

        var verses = new List<VerseTextDto>();

        for (var verseNumber = firstVerse; verseNumber <= lastVerse; verseNumber++)
        {
            verses.Add(new VerseTextDto
            {
                VerseNumber = verseNumber,
                ReferenceLabel = $"{book} {startChapter}:{verseNumber}",
                Text = $"Mock passage text for {book} {startChapter}:{verseNumber}"
            });
        }

        return verses;
    }
}
