const url = "https://localhost:7091/";
const connection = new signalR.HubConnectionBuilder()
  .withUrl(url + "offers")
  .configureLogging(signalR.LogLevel.Information)
  .build();

async function start() {
  try {
    await connection.start();
    console.log("SignalR connected");

    $.get(url + "api/Offer", function (data, status) {
      $("#offerValue").text("Begin price : " + data + "$");
    });
  } catch (err) {
    console.log(err);
    setTimeout(() => {
      start();
    }, 5000);
  }
}

start();

connection.on("ReceiveConnectInfo", (message) => {
  let element = document.querySelector("#info");
  element.innerHTML = message;
});

connection.on("ReceiveDisconnectInfo", (message) => {
  let element = document.querySelector("#info2");
  element.innerHTML = message;
});

connection.on("ButtonClicked", (username) => {
  let resultElement = document.querySelector("#result");
  resultElement.innerHTML = `${username} is increasing the offer!`;
  connection.invoke("IncreaseOffer");
});

connection.on("UpdateButtonVisibility", (shouldHide) => {
  let button = document.querySelector("#increaseButton");
  if (shouldHide) {
    button.disabled = true;
  } else {
    button.disabled = false;
  }
});

connection.on("ShowWinner", (username) => {
  let resultElement = document.querySelector("#result");
  resultElement.innerHTML = `${username} has won!`;
  // ensure button visibility for all users
  document.querySelector("#increaseButton").disabled = false;
});

function IncreaseOffer() {
  const user = document.querySelector("#user").value;

  // send signalR message to increase offer
  connection.invoke("IncreaseOffer", user).catch((err) => console.error(err));
}
