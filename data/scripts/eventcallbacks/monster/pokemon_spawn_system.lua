local shinyChance = 5
local christmasChance = 4
local halloweenChance = 4
local megaChance = 1

local christmasPokes = {
    {name = "Snorlax", newName = "Santa Snorlax"},
    {name = "Diglett", newName = "Xmas Diglett"},
    {name = "Caterpie", newName = "Xmas Caterpie"},
    {name = "Psyduck", newName = "Xmas Psyduck"},
    {name = "Seel", newName = "Xmas Seel"},
    {name = "Pikachu", newName = "Xmas Pikachu"},
    {name = "Jynx", newName = "Xmas Jynx"},
    {name = "Bulbasaur", newName = "Xmas Bulbasaur"},
    {name = "Ditto", newName = "Xmas Ditto"},
    {name = "Elekid", newName = "Xmas Elekid"},
    {name = "Eevee", newName = "Xmas Eevee"},
    {name = "Charmander", newName = "Xmas Charmander"},
    {name = "Squirtle", newName = "Xmas Squirtle"},
    {name = "Rattata", newName = "Xmas Rattata"},
    {name = "Golbat", newName = "Xmas Golbat"},
    {name = "Aipom", newName = "Xmas Aipom"},
    {name = "Ledyba", newName = "Xmas Ledyba"},
    {name = "Totodile", newName = "Xmas Totodile"},
    {name = "Abra", newName = "Xmas Abra"},
    {name = "Chikorita", newName = "Xmas Chikorita"},
    {name = "Meowth", newName = "Xmas Meowth"},
    {name = "Gastly", newName = "Xmas Gastly"},
    {name = "Jigglypuff", newName = "Xmas Jigglypuff"},
    {name = "Clefairy", newName = "Xmas Clefairy"},
    {name = "Wooper", newName = "Xmas Wooper"},
    {name = "Togepi", newName = "Xmas Togepi"},
    {name = "Teddiursa", newName = "Xmas Teddiursa"},
    {name = "Machop", newName = "Xmas Machop"},
    {name = "Cubone", newName = "Xmas Cubone"},
    {name = "Hitmontop", newName = "Xmas Hitmontop"},
    {name = "Mantine", newName = "Xmas Mantine"},
    {name = "Blissey", newName = "Santa Blissey"},
    {name = "Miltank", newName = "Reindeer Miltank"},
    {name = "Armaldo", newName = "Grinch Armaldo"},
    {name = "Aggron", newName = "Snowman Aggron"},
    {name = "Sudowoodo", newName = "Decorated Sudowoodo"},
    {name = "Banette", newName = "Grinch Banette"}
}

local pokemonTypes = {
    -- Gen 1 Starters and evolutions
    bulbasaur = {"grass", "poison"},
    ivysaur = {"grass", "poison"},
    venusaur = {"grass", "poison"},
    
    charmander = {"fire", nil},
    charmeleon = {"fire", nil},
    charizard = {"fire", "flying"},
    
    squirtle = {"water", nil},
    wartortle = {"water", nil},
    blastoise = {"water", nil},
    
    -- Bug types
    caterpie = {"bug", nil},
    metapod = {"bug", nil},
    butterfree = {"bug", "flying"},
    weedle = {"bug", "poison"},
    kakuna = {"bug", "poison"},
    beedrill = {"bug", "poison"},
    
    -- Normal/Flying
    pidgey = {"normal", "flying"},
    pidgeotto = {"normal", "flying"},
    pidgeot = {"normal", "flying"},
    spearow = {"normal", "flying"},
    fearow = {"normal", "flying"},
    
    -- Normal
    rattata = {"normal", nil},
    raticate = {"normal", nil},
    
    -- Electric
    pikachu = {"electric", nil},
    raichu = {"electric", nil},
    
    -- Ground
    sandshrew = {"ground", nil},
    sandslash = {"ground", nil},
    
    -- Poison
    nidoran_f = {"poison", nil},
    nidorina = {"poison", nil},
    nidoqueen = {"poison", "ground"},
    nidoran_m = {"poison", nil},
    nidorino = {"poison", nil},
    nidoking = {"poison", "ground"},
    
    -- Fairy
    clefairy = {"fairy", nil},
    clefable = {"fairy", nil},
    
    -- Fire
    vulpix = {"fire", nil},
    ninetales = {"fire", nil},
    
    -- Normal/Fairy
    jigglypuff = {"normal", "fairy"},
    wigglytuff = {"normal", "fairy"},
    
    -- Poison/Flying
    zubat = {"poison", "flying"},
    golbat = {"poison", "flying"},
    
    -- Grass/Poison
    oddish = {"grass", "poison"},
    gloom = {"grass", "poison"},
    vileplume = {"grass", "poison"},
    
    -- Bug/Grass
    paras = {"bug", "grass"},
    parasect = {"bug", "grass"},
    
    -- Bug/Poison
    venonat = {"bug", "poison"},
    venomoth = {"bug", "poison"},
    
    -- Ground
    diglett = {"ground", nil},
    dugtrio = {"ground", nil},
    
    -- Normal
    meowth = {"normal", nil},
    persian = {"normal", nil},
    
    -- Water
    psyduck = {"water", nil},
    golduck = {"water", nil},
    
    -- Fighting
    mankey = {"fighting", nil},
    primeape = {"fighting", nil},
    
    -- Fire
    growlithe = {"fire", nil},
    arcanine = {"fire", nil},
    
    -- Water
    poliwag = {"water", nil},
    poliwhirl = {"water", nil},
    poliwrath = {"water", "fighting"},
    
    -- Psychic
    abra = {"psychic", nil},
    kadabra = {"psychic", nil},
    alakazam = {"psychic", nil},
    
    -- Fighting
    machop = {"fighting", nil},
    machoke = {"fighting", nil},
    machamp = {"fighting", nil},
    
    -- Grass/Poison
    bellsprout = {"grass", "poison"},
    weepinbell = {"grass", "poison"},
    victreebel = {"grass", "poison"},
    
    -- Water/Poison
    tentacool = {"water", "poison"},
    tentacruel = {"water", "poison"},
    
    -- Rock/Ground
    geodude = {"rock", "ground"},
    graveler = {"rock", "ground"},
    golem = {"rock", "ground"},
    
    -- Fire
    ponyta = {"fire", nil},
    rapidash = {"fire", nil},
    
    -- Water/Psychic
    slowpoke = {"water", "psychic"},
    slowbro = {"water", "psychic"},
    
    -- Electric/Steel
    magnemite = {"electric", "steel"},
    magneton = {"electric", "steel"},
    
    -- Normal/Flying
    farfetchd = {"normal", "flying"},
    
    -- Normal
    doduo = {"normal", "flying"},
    dodrio = {"normal", "flying"},
    
    -- Water
    seel = {"water", nil},
    dewgong = {"water", "ice"},
    
    -- Poison
    grimer = {"poison", nil},
    muk = {"poison", nil},
    
    -- Water
    shellder = {"water", nil},
    cloyster = {"water", "ice"},
    
    -- Ghost/Poison
    gastly = {"ghost", "poison"},
    haunter = {"ghost", "poison"},
    gengar = {"ghost", "poison"},
    
    -- Rock/Ground
    onix = {"rock", "ground"},
    
    -- Psychic
    drowzee = {"psychic", nil},
    hypno = {"psychic", nil},
    
    -- Water
    krabby = {"water", nil},
    kingler = {"water", nil},
    
    -- Electric
    voltorb = {"electric", nil},
    electrode = {"electric", nil},
    
    -- Grass/Psychic
    exeggcute = {"grass", "psychic"},
    exeggutor = {"grass", "psychic"},
    
    -- Ground
    cubone = {"ground", nil},
    marowak = {"ground", nil},
    
    -- Fighting
    hitmonlee = {"fighting", nil},
    hitmonchan = {"fighting", nil},
    
    -- Normal
    lickitung = {"normal", nil},
    
    -- Poison
    koffing = {"poison", nil},
    weezing = {"poison", nil},
    
    -- Rock/Ground
    rhyhorn = {"rock", "ground"},
    rhydon = {"rock", "ground"},
    
    -- Normal
    chansey = {"normal", nil},
    
    -- Grass
    tangela = {"grass", nil},
    
    -- Normal
    kangaskhan = {"normal", nil},
    
    -- Water
    horsea = {"water", nil},
    seadra = {"water", nil},
    
    -- Water
    goldeen = {"water", nil},
    seaking = {"water", nil},
    
    -- Water
    staryu = {"water", nil},
    starmie = {"water", "psychic"},
    
    -- Psychic/Fairy
    mr_mime = {"psychic", "fairy"},
    
    -- Bug/Steel
    scyther = {"bug", "flying"},
    
    -- Electric
    electabuzz = {"electric", nil},
    
    -- Fire
    magmar = {"fire", nil},
    
    -- Bug/Fighting
    pinsir = {"bug", nil},
    
    -- Normal
    tauros = {"normal", nil},
    
    -- Water
    magikarp = {"water", nil},
    gyarados = {"water", "flying"},
    
    -- Water/Ice
    lapras = {"water", "ice"},
    
    -- Normal
    ditto = {"normal", nil},
    
    -- Normal
    eevee = {"normal", nil},
    vaporeon = {"water", nil},
    jolteon = {"electric", nil},
    flareon = {"fire", nil},
    
    -- Normal/Psychic
    porygon = {"normal", nil},
    
    -- Rock/Water
    omanyte = {"rock", "water"},
    omastar = {"rock", "water"},
    kabuto = {"rock", "water"},
    kabutops = {"rock", "water"},
    
    -- Rock/Flying
    aerodactyl = {"rock", "flying"},
    
    -- Normal
    snorlax = {"normal", nil},
    
    -- Ice/Flying
    articuno = {"ice", "flying"},
    
    -- Electric/Flying
    zapdos = {"electric", "flying"},
    
    -- Fire/Flying
    moltres = {"fire", "flying"},
    
    -- Dragon
    dratini = {"dragon", nil},
    dragonair = {"dragon", nil},
    dragonite = {"dragon", "flying"},
    
    -- Psychic
    mewtwo = {"psychic", nil},
    mew = {"psychic", nil}
}

function setPokemonTypes(creature)
    if not creature then
        return false
    end
    
    local pokemonName = creature:getName():lower()
    
    pokemonName = pokemonName:gsub("^shiny ", "")
    pokemonName = pokemonName:gsub("^xmas ", "")
    pokemonName = pokemonName:gsub("^santa ", "")
    pokemonName = pokemonName:gsub("^reindeer ", "")
    pokemonName = pokemonName:gsub("^grinch ", "")
    pokemonName = pokemonName:gsub("^snowman ", "")
    pokemonName = pokemonName:gsub("^decorated ", "")
    
    local types = pokemonTypes[pokemonName]
    if types then
        if types[1] then
        end
        
        if types[2] then
        end
    else
    end
    
    return true
end

function setPokemonCombatBehavior(creature)
    if not creature then
        return false
    end
    
    local master = creature:getMaster()
    if not master then
        return true
    end
    
    creature:setFollowCreature(master)
    
    return true
end

function checkPokemonMoves(creature)
    if not creature then
        return false
    end
    
    return true
end

function processPokemonSpawn(creature, position, artificial)
    if not creature or not creature:isMonster() then
        return true
    end
    
    local name = creature:getName()
    if not name then
        return true
    end

    addEvent(function()
        if creature and creature:isMonster() then
            setPokemonTypes(creature)
            setPokemonCombatBehavior(creature)
            checkPokemonMoves(creature)
        end
    end, 100)
    
    return true
end

_G.setPokemonTypes = setPokemonTypes
_G.setPokemonCombatBehavior = setPokemonCombatBehavior
_G.checkPokemonMoves = checkPokemonMoves
_G.processPokemonSpawn = processPokemonSpawn