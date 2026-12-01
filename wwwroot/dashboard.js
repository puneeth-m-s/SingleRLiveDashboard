const connectionState = document.getElementById("connectionState");
const meterInput = document.getElementById("meterId");
const subscriptionState = document.getElementById("subscriptionState");
let currentMeterId = null;

const connection = new signalR.HubConnectionBuilder()
  .withUrl("/hubs/monitoring")
  .withAutomaticReconnect()
  .configureLogging(signalR.LogLevel.Information)
  .build();

function setConnectionState(text, cssClass) {
  connectionState.textContent = text;
  connectionState.className = `state ${cssClass}`;
}

connection.onreconnecting(() => setConnectionState("Reconnecting", "reconnecting"));
connection.onreconnected(async () => {
  setConnectionState("Connected", "connected");
  if (currentMeterId) {
    await connection.invoke("JoinMeterGroup", currentMeterId);
  }
});
connection.onclose(() => setConnectionState("Disconnected", "disconnected"));

connection.on("PingStatusUpdated", update => {
  const status = update.status.toLowerCase();
  const response = update.responseTimeMs == null ? "No response time" : `${update.responseTimeMs} ms`;
  addEvent(
    "pingEvents",
    status,
    `<strong>Meter ${escapeHtml(update.meterId)}</strong>
     <div class="meta">${escapeHtml(update.message || response)} · ${formatTime(update.timestamp)}</div>`
  );
});

connection.on("CommandStatusUpdated", update => {
  addEvent(
    "commandEvents",
    update.status.toLowerCase(),
    `<strong>${escapeHtml(update.commandId)} · Meter ${escapeHtml(update.meterId)}</strong>
     <div class="meta">${escapeHtml(update.details || "Status updated")} · ${formatTime(update.timestamp)}</div>`
  );
});

function addEvent(containerId, status, content) {
  const container = document.getElementById(containerId);
  const event = document.createElement("div");
  event.className = "event";
  event.innerHTML = `
    <span class="badge ${escapeHtml(status)}">${escapeHtml(status)}</span>
    <div>${content}</div>
  `;
  container.prepend(event);

  while (container.children.length > 20) {
    container.lastElementChild.remove();
  }
}

function escapeHtml(value) {
  const element = document.createElement("span");
  element.textContent = value == null ? "" : String(value);
  return element.innerHTML;
}

function formatTime(timestamp) {
  const date = new Date(timestamp);
  return Number.isNaN(date.getTime()) ? timestamp : date.toLocaleTimeString();
}

async function startConnection() {
  setConnectionState("Connecting", "connecting");
  try {
    await connection.start();
    setConnectionState("Connected", "connected");
  } catch (error) {
    setConnectionState("Disconnected", "disconnected");
    console.error(error);
  }
}

document.getElementById("joinButton").addEventListener("click", async () => {
  const meterId = meterInput.value.trim();
  if (!meterId) return;

  await connection.invoke("JoinMeterGroup", meterId);
  currentMeterId = meterId;
  subscriptionState.textContent = `Subscribed to meter-${meterId}`;
});

document.getElementById("leaveButton").addEventListener("click", async () => {
  if (!currentMeterId) return;

  await connection.invoke("LeaveMeterGroup", currentMeterId);
  subscriptionState.textContent = "Not subscribed";
  currentMeterId = null;
});

async function postJson(url, body) {
  const response = await fetch(url, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(body)
  });

  if (!response.ok) {
    throw new Error(`${response.status} ${await response.text()}`);
  }
  return response;
}

document.getElementById("pingOnlineButton").addEventListener("click", () =>
  postJson("/api/ping", {
    meterId: meterInput.value.trim(),
    status: "Online",
    responseTimeMs: 42,
    message: "Meter responded successfully"
  }).catch(console.error));

document.getElementById("pingOfflineButton").addEventListener("click", () =>
  postJson("/api/ping", {
    meterId: meterInput.value.trim(),
    status: "Offline",
    responseTimeMs: null,
    message: "Ping timed out"
  }).catch(console.error));

document.getElementById("commandSuccessButton").addEventListener("click", () =>
  postJson("/api/command/lifecycle", {
    meterId: meterInput.value.trim(),
    commandId: `CMD-${Date.now().toString().slice(-6)}`,
    failed: false,
    delayMs: 700
  }).catch(console.error));

document.getElementById("commandFailedButton").addEventListener("click", () =>
  postJson("/api/command/lifecycle", {
    meterId: meterInput.value.trim(),
    commandId: `CMD-${Date.now().toString().slice(-6)}`,
    failed: true,
    delayMs: 700
  }).catch(console.error));

startConnection();
