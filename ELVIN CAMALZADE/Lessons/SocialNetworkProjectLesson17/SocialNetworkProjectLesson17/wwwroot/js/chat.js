"use strict";

var connection = new signalR.HubConnectionBuilder().withUrl("/chathub").build();

connection.start()
    .then((data) => {
    getAllUsers();
    })
    .catch((error) => {
        return console.error(error.toString());
});

let element = document.querySelector("#alert");
element.style.display = "none";

// when connected :
connection.on("Connect", (info) => {
    getAllUsers();
    element.style.display = "block";
    element.innerHTML = info;
    setTimeout(() => {
        element.innerHTML = "";
        element.style.display = "none";
    }, 5000);
});

// when disconnected : 
connection.on("Disconnect", (info) => {
    getAllUsers();
    element.style.display = "block";
    element.innerHTML = info;
    setTimeout(() => {
        element.innerHTML = "";
        element.style.display = "none";
    }, 5000);
});

connection.on("ReceiveNotification", () => {
    getMyRequests();
    getAllUsers();
});

async function sendFollowCall(id) {
    await connection.invoke("SendFollow", id);
}