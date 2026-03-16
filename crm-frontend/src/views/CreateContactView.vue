<template>
  <div class="customer-page">
    <div class="form-card">
      <h2>Create Contact</h2>

      <div v-if="canCreate()">
        <BaseInput
          label="Contact Name"
          v-model="contact.name"
          :customClass="{
            'is-invalid': errors.name.length,
          }"
        />
        <div v-for="err in errors.name" :key="err" class="text-danger small">
          {{ err }}
        </div>
        <BaseInput
          label="Email"
          v-model="contact.email"
          :customClass="{
            'is-invalid': errors.email.length,
          }"
        />
        <div v-for="err in errors.email" :key="err" class="text-danger small">
          {{ err }}
        </div>
        <BaseInput
          label="Phone"
          v-model="contact.phone"
          :customClass="{
            'is-invalid': errors.phone.length,
          }"
        />
        <div v-for="err in errors.phone" :key="err" class="text-danger small">
          {{ err }}
        </div>
        <BaseInput
          label="Position"
          v-model="contact.position"
          :customClass="{
            'is-invalid': errors.position.length,
          }"
        />
        <div
          v-for="err in errors.position"
          :key="err"
          class="text-danger small"
        >
          {{ err }}
        </div>
        <div>
          <label class="form-label">Customer </label>

          <select
            v-model="contact.customerId"
            class="form-control"
            :class="{
              'is-invalid': errors.customerid.length,
            }"
          >
            <option value="" disabled>Select Customer</option>

            <option
              v-for="customer in customers"
              :key="customer.id"
              :value="customer.id"
              :disabled="customer.status === 'Inactive'"
            >
              {{ customer.companyName }}
              {{
                customer.status === "Inactive"
                  ? "(Inactive — cannot select)"
                  : ""
              }}
            </option>
          </select>

          <div
            v-for="err in errors.customerid"
            :key="err"
            class="text-danger small"
          >
            {{ err }}
          </div>
        </div>
        <div class="button-group">
          <BaseButton class="btn btn-secondary" @click="goback">
            Back
          </BaseButton>

          <BaseButton class="btn btn-primary" @click="createContact">
            Create
          </BaseButton>
        </div>
      </div>

      <div v-else>
        <p>You do not have permission to create Contacts.</p>
      </div>
    </div>
  </div>
</template>
<script>
import api from "@/services/api";
import BaseInput from "@/components/BaseInput.vue";
import BaseButton from "@/components/BaseButton.vue";

export default {
  name: "CreateContactView",
  components: {
    BaseButton,
    BaseInput,
  },
  data() {
    return {
      contact: {
        name: "",
        email: "",
        phone: "",
        position: "",
        customerId: "",
      },
      errors: {
        name: [],
        email: [],
        position: [],
        phone: [],
        customerid: [],
      },
      customers: [],
    };
  },
  watch: {
    "contact.email"() {
      this.errors.email = [];
    },
    "contact.name"() {
      this.errors.name = [];
    },
    "contact.phone"() {
      this.errors.phone = [];
    },
    "customer.address"() {
      this.errors.address = [];
    },
    "contact.position"() {
      this.errors.position = [];
    },
    "contact.customerId"() {
      this.errors.customerid = [];
    },
  },
  computed: {
    role() {
      return this.$store.state.user.role;
    },
  },
  async mounted() {
    const response = await api.get("/customer/search");
    this.customers = response.data;
  },

  methods: {
    canCreate() {
      return ["Admin", "SalesRep"].includes(this.role);
    },
    validateForm() {
      this.errors.name = [];
      this.errors.email = [];
      this.errors.phone = [];
      this.errors.position = [];
      this.errors.customerid = [];

      if (!this.contact.name.trim()) {
        this.errors.name.push("Contact name is required");
      }

      // ✅ Email
      if (!this.contact.email.trim()) {
        this.errors.email.push("Email is required");
      } else if (!/\S+@\S+\.\S+/.test(this.contact.email)) {
        this.errors.email.push("Invalid email format");
      }
       const phoneRegex = /^\+?[0-9]{10,15}$/;
      if (this.contact.phone && !phoneRegex.test(this.contact.phone)) {
        this.errors.phone.push("Enter a valid phone number");
      }

      if (this.contact.position && typeof this.contact.position !== "string") {
        this.errors.position.push("Position must be text");
      }
      if (!this.contact.customerId) {
        this.errors.customerid.push("Customer is required");
      }

      return (
        !this.errors.email.length &&
        !this.errors.name.length &&
        !this.errors.phone.length &&
        !this.errors.position.length &&
        !this.errors.customerid.length
      );
    },

    async createContact() {
      if (!this.validateForm()) {
        console.log("Validation failed", this.errors);
        return;
      }

      try {
        const response = await api.post("/contact", {
          name: this.contact.name,
          position: this.contact.position,
          email: this.contact.email,
          phone: this.contact.phone,
          customerId: this.contact.customerId,
        });

        this.$toast.success("Contact Created Successfully!");
        console.log("Created:", response.data);

        this.contact = {
          name: "",
          email: "",
          phone: "",
          position: "",
          customerId: null,
        };
        this.$router.replace("/contactlist");
      } catch (err) {
        if (!err.response) {
          this.$toast.error("Network error Server may be down!");
          return;
        }

        const status = err.response.status;
        const message = err.response.data?.message;
        const error = err.response.data?.errors;

        if (status === 401) {
          this.$toast.error("Sesson expired Please login again!");
          this.$router.push("/login");
        } else if (status === 403) {
          this.$toast.error(message || "You are not allowed !");
        } else if (status === 400 && message) {
          this.$toast.error(message || "Invalid Request !");
        } else if (status === 400 && error) {
          Object.keys(err.response.data.errors).forEach((key) => {
            this.errors[key.toLowerCase()] = err.response.data.errors[key];
          });
        } else if (status === 404) {
          this.$toast.error(message || "Customer not found!");
        } else {
          this.$toast.error("An unexpected error occcured!");
        }
      }
    },
    goback() {
      this.$router.push("/contactlist");
    },
  },
};
</script>
<style scoped>
.customer-page {
  min-height: 100vh;
  background: linear-gradient(180deg, #eef2f7 0%, #f8fafc 100%);
  padding: 20px;
}

.form-card {
  max-width: 450px;
  margin: 50px auto;
  padding: 20px;
  background-color: white;
  border-radius: 10px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
  display: flex;
  flex-direction: column;
  gap: 15px;
}
.button-group {
  display: flex;
  justify-content: flex-end;
  align-items: space-between;
  gap: 10px;

  gap: 12px;
  margin-top: 20px;
}

@media (max-width: 480px) {
  .form-card {
    max-width: 90%;
    padding: 15px;
  }
}
.form-card h2 {
  font-size: 1.5rem;
  font-weight: 600;
  color: #1e293b;
  margin-bottom: 5px;
}
.form-control {
  appearance: auto;
  -webkit-appearance: auto;
  -moz-appearance: auto;
}
</style>
