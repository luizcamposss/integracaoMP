const form = document.getElementById("paymentForm");
const amountInput = document.getElementById("amount");
const descriptionInput = document.getElementById("description");
const message = document.getElementById("message");
const result = document.getElementById("result");
const paymentIdSpan = document.getElementById("paymentId");
const checkoutLink = document.getElementById("checkoutLink");
const openCheckoutBtn = document.getElementById("openCheckoutBtn");
const submitBtn = document.getElementById("submitBtn");

// Coloca aqui a URL da tua API
const API_URL = "http://localhost:5072/api/payment/create";

form.addEventListener("submit", async (event) => {
  event.preventDefault();

  message.textContent = "";
  result.classList.add("hidden");
  submitBtn.disabled = true;
  submitBtn.textContent = "Creating...";

  const amount = Number(amountInput.value);
  const description = descriptionInput.value.trim();

  if (amount <= 0) {
    message.textContent = "Amount must be greater than zero.";
    submitBtn.disabled = false;
    submitBtn.textContent = "Create Payment";
    return;
  }

  if (!description) {
    message.textContent = "Description is required.";
    submitBtn.disabled = false;
    submitBtn.textContent = "Create Payment";
    return;
  }

  try {
    const response = await fetch(API_URL, {
      method: "POST",
      headers: {
        "Content-Type": "application/json"
      },
      body: JSON.stringify({
        amount,
        description
      })
    });

    const data = await response.json();

    if (!response.ok) {
      message.textContent = data.message || "Error creating payment.";
      submitBtn.disabled = false;
      submitBtn.textContent = "Create Payment";
      return;
    }

    paymentIdSpan.textContent = data.paymentId;
    checkoutLink.href = data.checkoutUrl;
    checkoutLink.textContent = data.checkoutUrl;

    openCheckoutBtn.onclick = () => {
      window.open(data.checkoutUrl, "_blank");
    };

    result.classList.remove("hidden");
    message.textContent = "Payment created successfully.";
  } catch (error) {
    message.textContent = "Could not connect to API.";
    console.error(error);
  } finally {
    submitBtn.disabled = false;
    submitBtn.textContent = "Create Payment";
  }
});