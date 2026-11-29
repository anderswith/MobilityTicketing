-- Henter den aktuelle sædetæller fra Redis.
-- KEYS[1] er den første nøgle, der sendes som argument til scriptet.
local value = redis.call('GET', KEYS[1])

-- Kontrollerer, om nøglen eksisterer.
-- Hvis nøglen mangler, er antallet af ledige sæder ukendt.
if not value then
    return {err = 'availability unknown'}
end

-- Konverterer værdien fra Redis til et tal.
local current = tonumber(value)

-- Validerer, at værdien er et gyldigt antal ledige sæder.
-- not current: Værdien kunne ikke konverteres til et tal.
-- current < 0: Antallet af ledige sæder må ikke være negativt.
-- current % 1 ~= 0: Værdien skal være et heltal.
if not current or current < 0 or current % 1 ~= 0 then
    return {err = 'invalid availability'}
end

-- Hvis der ikke er flere ledige sæder, returneres -1.
-- Den gemte værdi i Redis forbliver uændret.
if current == 0 then
    return -1
end

-- Reducerer antallet af ledige sæder med 1.
-- Returnerer det nye antal ledige sæder.
-- Nøglens eksisterende TTL bevares.
return redis.call('DECR', KEYS[1])