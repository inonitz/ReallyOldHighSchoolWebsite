var ClockStrings = getTimeAttribs();

window.setInterval(setClockAttribs, 1000); // update every second
window.setInterval(SetViewAndDate, 1000);  // update every second

function getTimeAttribs() {
    var date = new Date();
    var Hours = date.getHours();
    var Mins = date.getMinutes();
    if (Mins < 10) {
        Mins = "0" + Mins.toString();
    }

    if (Hours > 11) {
        Hours = " PM";
    } else {
        Hours = " AM";
    }

    var DateString = date.toLocaleDateString(date.getDate(), { weekday: 'long' }) + ", " + date.getDate() + "/" + date.getMonth() + "/" + date.getFullYear();
    var CurrentHourString = date.getHours() + ":" + Mins + Hours;
    return [DateString, CurrentHourString];
}

function SetViewAndDate(DataArray) {
    document.getElementsByClassName("ViewDate")[0].innerHTML = ClockStrings[0];
    document.getElementsByClassName("ViewTime")[0].innerHTML = ClockStrings[1];
}

function setClockAttribs() {
    ClockStrings = getTimeAttribs();
}