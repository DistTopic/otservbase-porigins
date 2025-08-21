filledPokeball = 2325
maxFilledBalls = 6
firstPortrait = 27117
stonesId = {
{"Water", 2267},
{"Fire", 1}
}

maxBoost = 50
summonMaxLevel = 200 -- maximum level of pokes
maxVitamins = 10
shinyChance = 2
flyFloor = 460 
moveWords = {"m1", "m2", "m3", "m4", "m5", "m6", "m7", "m8", "m9", "m10", "m11", "m12"}
legendaryIndex = {144, 145, 146, 150, 151, 243, 244, 245, 249, 250, 251, 377, 378, 379, 380, 381, 382, 383, 384, 385, 386}
arenaLastPlayerId = 0

damageMultiplierMoves = {areawaves = 2.75, singletargetweak = 2.0, singletarget = 3.5, singletargetstrong = 4.0, areatarget = 3.0, frontlinear = 5.0, frontarea = 4.0, passive = 3.0, ultimate = 6.0}
summonLevelDamageBuff = 0.008 -- buff due to summon's level
playerLevelDamageBuff = 0.0005 -- buff due to player's level
summonBoostDamageBuff = 0.008 -- buff due to summon's boost
summonLoveDamageBuff = 0.0002 -- buff due to summon's love
vitaminStatusBuff = 1.2
hunterDamageBuff = 1.1
blockerHealthBuff = 1.25
catcherCatchBuff = 1.1
explorerExperienceBuff = 1.15
healerHealBuff = 2.0

storageDelay = 1000
storageDelayBag = 1001
baseStorageTries = 61000
baseStorageCatches = 64000
baseStorageDex = 67000
baseStorageMove = 45000

storageRide = 5000
storageFly = 5001
storageSurf = 5002
storageEvolving = 5003
storageTutorial = 5004
storageDelayTeleport = 5005
storageBike = 5006
storageDelayDesbugar = 5007
storageDive = 5008
storageAutoLoot = 5009
storageBagEvent = 5010
storageArenaEvent = 5011
storageSoccerEvent = 5012
storageEvent = 5013
storageTokens = 5014
storageLastLegendaryKilled = 5015
storageDuelNpc = 5016
storageDuelNpcStatus = 5017
storageTeleportTc = 5018
storageEvolutionAncient = 5019
storageArenaPvpEvent = 5020
storageLogoutSpeed = 5021

storageCatchQuest = 91000
storageCatchQuestDay = 91001
storageCatchQuestNumber = 91002
storageCatchQuestStartCatch = 91003
storageCatchQuestTime = 91004
storageCatchQuestDifficulty = 91005

storageLeague = 91006
storageLeagueDone = 91007
storageLeagueTime = 91008
storageLeaguePotion = 91009
storageLeagueRevive = 910010

storageVictoryRoadTime = 91011

storageRedRequestPre = 91012

storageCatchQuestPoke = 91013

storageItemQuest = 91014
storageItemQuestDay = 91015
storageItemQuestNumber = 91016
storageItemQuestItem = 91017
storageItemQuestTime = 91018
storageItemQuestDifficulty = 91019

slotItems = {38680, 38681, 38682, 2263, 2270, 26820}
badgesPortraits = {26614, 26609, 26615, 26612, 26613, 26616, 26610, 26611, 38689, 38683, 38685, 38690, 38684, 38688, 38686, 38687}
badgeContainer = 38680

waterIds = {493, 4608, 4609, 4610, 4611, 4612, 4613, 4614, 4615, 4616, 4617, 4618, 4619, 4620, 4621, 4622, 4623, 4624, 4625, 7236, 10499, 15401, 15402, 4820, 4821, 4822, 4823, 4824, 4825, 4664, 4665, 4666}

balls = {
pokeball = {emptyId = 26662, usedOn = 26661, usedOff = 26672, effectFail = 734, effectSucceed = 735, missile = 55, effectRelease = 308, chanceMultiplier = 1.0},
greatball = {emptyId = 26660, usedOn = 26663, usedOff = 26675, effectFail = 738, effectSucceed = 739, missile = 57, effectRelease = 309, chanceMultiplier = 1.2},
superball = {emptyId = 26659, usedOn = 26669, usedOff = 26674, effectFail = 736, effectSucceed = 737, missile = 56, effectRelease = 879, chanceMultiplier = 1.3},
ultraball = {emptyId = 26688, usedOn = 26670, usedOff = 26681, effectFail = 740, effectSucceed = 741, missile = 58, effectRelease = 311, chanceMultiplier = 1.4},
premierball = {emptyId = 26683, usedOn = 26666, usedOff = 26678, effectFail = 321, effectSucceed = 322, missile = 129, effectRelease = 310, chanceMultiplier = 1.5},
safariball = {emptyId = 26685, usedOn = 26667, usedOff = 26679, effectFail = 323, effectSucceed = 324, missile = 128, effectRelease = 315, chanceMultiplier = 1.0},
lamp = {emptyId = 2272, usedOn = 2325, usedOff = 23255, effectFail = 734, effectSucceed = 735, missile = 55, effectRelease = 308, chanceMultiplier = 1.0}
}

ropeSpots = {
    384, 418, 8278, 8592, 13189, 14435, 14436, 14857, 15635, 19518, 24621, 24622, 24623, 24624, 26019
}

function getNeededExp(level) 
	return (50 * (level * level * level - 6 * level * level + 17 * level - 12) / 3) 
end

function statusGainFormula(playerLevel, summonLevel, summonBoost, pokeLove)
	return (1.0 + summonLevel * summonLevelDamageBuff + playerLevel * playerLevelDamageBuff + summonBoost * summonBoostDamageBuff + pokeLove * summonLoveDamageBuff)
end

function damageFormula(playerLevel, summonLevel, summonBoost, pokeLove)
	return statusGainFormula(playerLevel, summonLevel, summonBoost, pokeLove)
end

function defenseFormula(playerLevel, summonLevel, summonBoost, pokeLove)
	return (1.0 / 600.0 * statusGainFormula(playerLevel, summonLevel, summonBoost, pokeLove))
end

function getBallKey(uid)
	for key, value in pairs(balls) do
		if uid == value.emptyId or uid == value.usedOn or uid == value.usedOff then
			return key
		end
	end
	return "pokeball"
end

function Monster.getTotalHealth(self)
	local monsterType = MonsterType(self:getName())
	if self:isPokemon() then
		local total = math.floor(monsterType:getMaxHealth() * statusGainFormula(self:getMaster():getLevel(), self:getLevel(), self:getBoost(), self:getLove()))
		if self:getMaster():getVocation():getName() == "Blocker" then
			total = total * blockerHealthBuff
		end
		local vitamins = self:getUsedVitaminsNumber("hp")
		if vitamins > 0 then
			total = total + math.floor(monsterType:getMaxHealth() * vitamins / maxVitamins * vitaminStatusBuff)
		end
		return total
	elseif self:isMonster() then
		return math.floor(monsterType:getMaxHealth() * statusGainFormula(0, self:getLevel(), 0, 0))
	end
	return 0
end

function Monster.getTotalHealthVocationContribution(self)
	local monsterType = MonsterType(self:getName())
	if self:isPokemon() then
		if self:getMaster():getVocation():getName() == "Blocker" then
			return math.floor(monsterType:getMaxHealth() * statusGainFormula(self:getMaster():getLevel(), self:getLevel(), self:getBoost(), self:getLove()) * (blockerHealthBuff - 1.0))
		end
	end
	return 0
end

function Monster.getTotalHealthPlayerContribution(self)
	local monsterType = MonsterType(self:getName())
	if self:isPokemon() then 
		return math.floor(monsterType:getMaxHealth() * (statusGainFormula(self:getMaster():getLevel(), 0, 0, 0) - statusGainFormula(0, 0, 0, 0)))
	end
	return 0
end

function Monster.getTotalHealthSummonLevelContribution(self)
	local monsterType = MonsterType(self:getName())
	if self:isPokemon() then 
		return math.floor(monsterType:getMaxHealth() * (statusGainFormula(0, self:getLevel(), 0, 0) - statusGainFormula(0, 0, 0, 0)))
	elseif self:isMonster() then
		return math.floor(monsterType:getMaxHealth() * (statusGainFormula(0, self:getLevel(), 0, 0) - statusGainFormula(0, 0, 0, 0)))	
	end	
	return 0
end

function Monster.getTotalHealthSummonBoostContribution(self)
	local monsterType = MonsterType(self:getName())
	if self:isPokemon() then 
		return math.floor(monsterType:getMaxHealth() * (statusGainFormula(0, 0, self:getBoost(), 0) - statusGainFormula(0, 0, 0, 0)))
	end
	return 0
end

function Monster.getTotalHealthSummonVitaminContribution(self)
	local monsterType = MonsterType(self:getName())
	if self:isPokemon() then 
		local vitamins = self:getUsedVitaminsNumber("hp")
		if vitamins > 0 then
			return math.floor(monsterType:getMaxHealth() * vitamins / maxVitamins * vitaminStatusBuff)
		end
	end
	return 0
end

function MonsterType.getMeleeDamage(self)
	local minMelee = 0
	local maxMelee = 0
	for i = 1, #self:getAttackList() do
		if self:getAttackList()[i].isMelee == 1 then	
			minMelee = minMelee - self:getAttackList()[i].minCombatValue		
			maxMelee = maxMelee - self:getAttackList()[i].maxCombatValue			
		end
	end
	local aveMelee = (minMelee + maxMelee) / 2
	return math.floor(aveMelee)
end

function Monster.getTotalMeleeAttack(self)
	local monsterType = MonsterType(self:getName())
	local minMelee = 0
	local maxMelee = 0
	for i = 1, #monsterType:getAttackList() do
		if monsterType:getAttackList()[i].isMelee == 1 then	
			minMelee = minMelee - monsterType:getAttackList()[i].minCombatValue		
			maxMelee = maxMelee - monsterType:getAttackList()[i].maxCombatValue			
		end
	end
	local aveMelee = (minMelee + maxMelee) / 2
	if self:isPokemon() then 
		local total = math.floor(aveMelee * statusGainFormula(self:getMaster():getLevel(), self:getLevel(), self:getBoost(), self:getLove()))
		if self:getMaster():getVocation():getName() == "Hunter" then
			total = total * hunterDamageBuff
		end
		local vitamins = self:getUsedVitaminsNumber("attack")
		if vitamins > 0 then
			total = total + math.floor(aveMelee * vitamins / maxVitamins * vitaminStatusBuff)
		end
		return total
	elseif self:isMonster() then
		return math.floor(aveMelee * statusGainFormula(0, self:getLevel(), 0, 0))	
	end
	return 0
end

function Monster.getTotalMeleeAttackPlayerContribution(self)
	local monsterType = MonsterType(self:getName())
	local minMelee = 0
	local maxMelee = 0
	for i = 1, #monsterType:getAttackList() do
		if monsterType:getAttackList()[i].isMelee == 1 then	
			minMelee = minMelee - monsterType:getAttackList()[i].minCombatValue		
			maxMelee = maxMelee - monsterType:getAttackList()[i].maxCombatValue			
		end
	end
	local aveMelee = (minMelee + maxMelee) / 2
	if self:isPokemon() then 
		return math.floor(aveMelee * (statusGainFormula(self:getMaster():getLevel(), 0, 0, 0) - statusGainFormula(0, 0, 0, 0)))
	end
	return 0
end

function Monster.getTotalMeleeAttackSummonLevelContribution(self)
	local monsterType = MonsterType(self:getName())
	local minMelee = 0
	local maxMelee = 0
	for i = 1, #monsterType:getAttackList() do
		if monsterType:getAttackList()[i].isMelee == 1 then	
			minMelee = minMelee - monsterType:getAttackList()[i].minCombatValue		
			maxMelee = maxMelee - monsterType:getAttackList()[i].maxCombatValue			
		end
	end
	local aveMelee = (minMelee + maxMelee) / 2
	if self:isPokemon() then 
		return math.floor(aveMelee * (statusGainFormula(0, self:getLevel(), 0, 0) - statusGainFormula(0, 0, 0, 0)))
	elseif self:isMonster() then
		return math.floor(aveMelee * (statusGainFormula(0, self:getLevel(), 0, 0) - statusGainFormula(0, 0, 0, 0)))
	end
	return 0
end

function Monster.getTotalMeleeAttackSummonBoostContribution(self)
	local monsterType = MonsterType(self:getName())
	local minMelee = 0
	local maxMelee = 0
	for i = 1, #monsterType:getAttackList() do
		if monsterType:getAttackList()[i].isMelee == 1 then	
			minMelee = minMelee - monsterType:getAttackList()[i].minCombatValue		
			maxMelee = maxMelee - monsterType:getAttackList()[i].maxCombatValue			
		end
	end
	local aveMelee = (minMelee + maxMelee) / 2
	if self:isPokemon() then 
		return math.floor(aveMelee * (statusGainFormula(0, 0, self:getBoost(), 0) - statusGainFormula(0, 0, 0, 0)))
	end
	return 0
end

function Monster.getTotalMeleeAttackVocationContribution(self)
	local monsterType = MonsterType(self:getName())
	local minMelee = 0
	local maxMelee = 0
	for i = 1, #monsterType:getAttackList() do
		if monsterType:getAttackList()[i].isMelee == 1 then	
			minMelee = minMelee - monsterType:getAttackList()[i].minCombatValue		
			maxMelee = maxMelee - monsterType:getAttackList()[i].maxCombatValue			
		end
	end
	local aveMelee = (minMelee + maxMelee) / 2
	if self:isPokemon() then 
		if self:getMaster():getVocation():getName() == "Hunter" then
			return math.floor(aveMelee * statusGainFormula(self:getMaster():getLevel(), self:getLevel(), self:getBoost(), self:getLove()) * (hunterDamageBuff - 1.0))
		end
	end
	return 0
end

function Monster.getTotalMeleeAttackVitaminContribution(self)
	local monsterType = MonsterType(self:getName())
	local minMelee = 0
	local maxMelee = 0
	for i = 1, #monsterType:getAttackList() do
		if monsterType:getAttackList()[i].isMelee == 1 then	
			minMelee = minMelee - monsterType:getAttackList()[i].minCombatValue		
			maxMelee = maxMelee - monsterType:getAttackList()[i].maxCombatValue			
		end
	end
	local aveMelee = (minMelee + maxMelee) / 2
	if self:isPokemon() then
		local vitamins = self:getUsedVitaminsNumber("attack")
		if vitamins > 0 then
			return math.floor(aveMelee * vitamins / maxVitamins * vitaminStatusBuff)
		end
	end
	return 0
end

function Monster.getTotalMagicAttack(self)
	local monsterType = MonsterType(self:getName())
	if self:isPokemon() then
		local total = math.floor(monsterType:getMoveMagicAttackBase() * statusGainFormula(self:getMaster():getLevel(), self:getLevel(), self:getBoost(), self:getLove()))
		if self:getMaster():getVocation():getName() == "Hunter" then
			total = total * hunterDamageBuff
		end
		local vitamins = self:getUsedVitaminsNumber("magicAttack")
		if vitamins > 0 then
			total = total + math.floor(monsterType:getMoveMagicAttackBase() * vitamins / maxVitamins * vitaminStatusBuff)
		end
		return total
	elseif self:isMonster() then
		return math.floor(monsterType:getMoveMagicAttackBase() * statusGainFormula(0, self:getLevel(), 0, 0))
	end
	return 0
end

function Monster.getTotalMagicAttackVocationContribution(self)
	local monsterType = MonsterType(self:getName())
	if self:isPokemon() then
		if self:getMaster():getVocation():getName() == "Hunter" then
			return math.floor(monsterType:getMoveMagicAttackBase() * statusGainFormula(self:getMaster():getLevel(), self:getLevel(), self:getBoost(), self:getLove()) * (hunterDamageBuff - 1.0))
		end
	end
	return 0
end

function Monster.getTotalMagicAttackPlayerContribution(self)
	local monsterType = MonsterType(self:getName())
	if self:isPokemon() then 
		return math.floor(monsterType:getMoveMagicAttackBase() * (statusGainFormula(self:getMaster():getLevel(), 0, 0, 0) - statusGainFormula(0, 0, 0, 0)))
	end
	return 0
end

function Monster.getTotalMagicAttackSummonLevelContribution(self)
	local monsterType = MonsterType(self:getName())
	if self:isPokemon() then 
		return math.floor(monsterType:getMoveMagicAttackBase() * (statusGainFormula(0, self:getLevel(), 0, 0) - statusGainFormula(0, 0, 0, 0)))
	elseif self:isMonster() then
		return math.floor(monsterType:getMoveMagicAttackBase() * (statusGainFormula(0, self:getLevel(), 0, 0) - statusGainFormula(0, 0, 0, 0)))
	end
	return 0
end

function Monster.getTotalMagicAttackSummonBoostContribution(self)
	local monsterType = MonsterType(self:getName())
	if self:isPokemon() then 
		return math.floor(monsterType:getMoveMagicAttackBase() * (statusGainFormula(0, 0, self:getBoost(), 0) - statusGainFormula(0, 0, 0, 0)))
	end
	return 0
end

function Monster.getTotalMagicAttackVitaminContribution(self)
	local monsterType = MonsterType(self:getName())
	if self:isPokemon() then 
		local vitamins = self:getUsedVitaminsNumber("magicAttack")
		if vitamins > 0 then
			return math.floor(monsterType:getMoveMagicAttackBase() * vitamins / maxVitamins * vitaminStatusBuff)
		end
	end
	return 0
end

function Monster.getTotalDefense(self)
	local monsterType = MonsterType(self:getName())
	if self:isPokemon() then
		local total = math.floor(monsterType:getDefense() * statusGainFormula(self:getMaster():getLevel(), self:getLevel(), self:getBoost(), self:getLove()))
		local vitamins = self:getUsedVitaminsNumber("defense")
		if vitamins > 0 then
			total = total + math.floor(monsterType:getDefense() * vitamins / maxVitamins * vitaminStatusBuff)
		end
		return total
	elseif self:isMonster() then
		return math.floor(monsterType:getDefense() * statusGainFormula(0, self:getLevel(), 0, 0))
	end
	return 0
end

function Monster.getTotalDefensePlayerContribution(self)
	local monsterType = MonsterType(self:getName())
	if self:isPokemon() then 
		return math.floor(monsterType:getDefense() * (statusGainFormula(self:getMaster():getLevel(), 0, 0, 0) - statusGainFormula(0, 0, 0, 0)))
	end
	return 0
end

function Monster.getTotalDefenseSummonLevelContribution(self)
	local monsterType = MonsterType(self:getName())
	if self:isPokemon() then 
		return math.floor(monsterType:getDefense() * (statusGainFormula(0, self:getLevel(), 0, 0) - statusGainFormula(0, 0, 0, 0)))
	elseif self:isMonster() then
		return math.floor(monsterType:getDefense() * (statusGainFormula(0, self:getLevel(), 0, 0) - statusGainFormula(0, 0, 0, 0)))
	end
	return 0
end

function Monster.getTotalDefenseSummonBoostContribution(self)
	local monsterType = MonsterType(self:getName())
	if self:isPokemon() then 
		return math.floor(monsterType:getDefense() * (statusGainFormula(0, 0, self:getBoost(), 0) - statusGainFormula(0, 0, 0, 0)))
	end
	return 0
end

function Monster.getTotalDefenseVitaminContribution(self)
	local monsterType = MonsterType(self:getName())
	if self:isPokemon() then 
		local vitamins = self:getUsedVitaminsNumber("defense")
		if vitamins > 0 then
			return math.floor(monsterType:getDefense() * vitamins / maxVitamins * vitaminStatusBuff)
		end
	end
	return 0
end

table.contains = function(array, value)
    for _, targetColumn in pairs(array) do
        if targetColumn == value then
            return true
        end
    end
    return false
end

string.split = function(str, sep)
    local res = {}
    for v in str:gmatch("([^" .. sep .. "]+)") do
        res[#res + 1] = v
    end
    return res
end

string.splitTrimmed = function(str, sep)
    local res = {}
    for v in str:gmatch("([^" .. sep .. "]+)") do
        res[#res + 1] = v:trim()
    end
    return res
end

string.trim = function(str)
    return str:match '^()%s*$' and '' or str:match '^%s*(.*%S)'
end