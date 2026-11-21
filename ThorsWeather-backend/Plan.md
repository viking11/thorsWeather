## Thorsweather plan

~~1. Undersøg om danskadresseapi kan bruges både til at finde adresser, og få koordinater på dem.~~

2. ~~Hvis muligt, integrer danskadresseapi søgefelt i frontend, tilføj leaflet kort til at vise hvor man har søgt~~
    - ~~eksempel på kald der giver højager
      13, https://api.danskadresseapi.dk/dawa/adgangsadresser/autocomplete?q=højager&postnr=8382&husnr=13~~
    - ~~material UI autocomplete~~
3. ~~Omstruktrurer backend til at tage hele objektet fra DMI, så vi får koordinaterne for vejr stationerne med.~~
4. ~~send parameter id med (specifikt temp_dry, da den giver temperatur), til at indsnævre kaldet så jeg ikke skal søge
   med offset~~
5. ~~Kig nærmere på hvordan denne kobling mellem søge punkt X i frontend, og vejr data fra backend skal laves...~~
    - ~~Når man har fundet en adresse og klikker på den, køres et endpoint til BE som sender koordinater med, svaret fra
      BE skal være den nærmeste vejr station.~~
    - ~~find nærmeste vejr station, brug haversinKm algoritme.~~

Skal fixes:

- ~~sørg for at "lat, lng" har samme navn gennem hele flowet.~~
- kig alle "todos" igennem og fix dem

URL som giver seneste times vejr temp, ved station id:

[//]: # (https://opendataapi.dmi.dk/v2/metObs/collections/observation/items?period=latest-hour&stationId=06072&parameterId=temp_dry&bbox-crs=https%3A%2F%2Fwww.opengis.net%2Fdef%2Fcrs%2FOGC%2F1.3%2FCRS84)