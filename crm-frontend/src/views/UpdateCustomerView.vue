<template>
  <div class="customer-page">
    <div class="form-card">
      <h2>Update Customer</h2>

      <div v-if="canCreate()">
        <BaseInput
          label="Company Name"
          v-model="customer.companyName"
          :class="{
            'is-invalid': errors.companyName.length,
            'is-valid': !errors.companyName.length && customer.companyName,
          }"
        />
        <div
          v-for="err in errors.companyName"
          :key="err"
          class="text-danger small"
        >
          {{ err }}
        </div>
        <BaseInput
          label="Email"
          v-model="customer.email"
          :class="{
            'is-invalid': errors.email.length,
            'is-valid': !errors.email.length && customer.email,
          }"
        />
        <div v-for="err in errors.email" :key="err" class="text-danger small">
          {{ err }}
        </div>
        <BaseInput
          label="Phone"
          v-model="customer.phone"
          :class="{
            'is-invalid': errors.phone.length,
            'is-valid': !errors.phone.length && customer.phone,
          }"
        />
        <div v-for="err in errors.phone" :key="err" class="text-danger small">
          {{ err }}
        </div>

        <BaseInput
          label="Address"
          v-model="customer.address"
          :class="{
            'is-invalid': errors.address.length,
            'is-valid': !errors.address.length && customer.address,
          }"
        />
        <div v-for="err in errors.address" :key="err" class="text-danger small">
          {{ err }}
        </div>
        <div class="status-field">
          <label class="form-label">Status</label>
          <div class="status-buttons">
            <span
              :class="[
                'status-active',
                customer.status === 'Active' ? 'selected' : '',
              ]"
              @click="customer.status = 'Active'"
            >
              Active
            </span>
            <span
              :class="[
                'status-inactive',
                customer.status === 'Inactive' ? 'selected' : '',
              ]"
              @click="customer.status = 'Inactive'"
            >
              Inactive
            </span>
          </div>
        </div>
        <div class="button-group">
          <BaseButton class="btn btn-secondary" @click="goback">
            Cancel
          </BaseButton>

          <BaseButton class="btn btn-primary" @click="updateCustomer">
            Update
          </BaseButton>
        </div>
      </div>

      <div v-else>
        <p>You do not have permission to update customers.</p>
      </div>
    </div>
  </div>
</template>
<script>
import api from "@/services/api";
import BaseInput from "@/components/BaseInput.vue";
import BaseButton from "@/components/BaseButton.vue";
export default {
  name: "UpdateCustomerView",

  components: {
    BaseInput,
    BaseButton,
  },
  data() {
    return {
      customer: {
        companyName: "",
        email: "",
        phone: "",
        address: "",
        status: "",
      },
      originalCustomer: {},
      errors: {
        companyName: [],
        email: [],
        phone: [],
        address: [],
        status: [],
      },
    };
  },
  computed: {
    role() {
      return this.$store.state.user.role;
    },
  },
  watch: {
    "customer.email"() {
      this.errors.email = [];
    },
    "customer.companyName"() {
      this.errors.companyName = [];
    },
    "customer.phone"() {
      this.errors.phone = [];
    },
    "customer.address"() {
      this.errors.address = [];
    },
    "customer.status"() {
      this.errors.status = [];
    },
  },
  mounted() {
    if (this.canCreate()) {
    this.fetchCustomer();
  }
  },

  methods: {
    canCreate() {
      return ["Admin", "SalesRep"].includes(this.role);
    },
    validateForm() {
      this.errors.companyName = [];
      this.errors.email = [];
      this.errors.phone = [];
      this.errors.address = [];
      this.errors.status = [];

      if (!this.customer.companyName.trim()) {
        this.errors.companyName.push("Company name is required");
      }

      // ✅ Email
      if (!this.customer.email.trim()) {
        this.errors.email.push("Email is required");
      } else if (!/\S+@\S+\.\S+/.test(this.customer.email)) {
        this.errors.email.push("Invalid email format");
      }

      // ✅ Phone
      const phoneRegex = /^\+?[0-9]{10,15}$/;
      if (!this.customer.phone.trim()) {
        this.errors.phone.push("Phone is required");
      }
      else if (!phoneRegex.test(this.customer.phone)) {
        this.errors.phone.push("Enter a valid phone number");
      }

      if (this.customer.address && typeof this.customer.address !== "string") {
        this.errors.address.push("Address must be text");
      }
      if (
        this.customer.status &&
        !["Active", "Inactive"].includes(this.customer.status)
      ) {
        this.errors.status.push("Status must be Active or Inactive");
      }

      return (
        !this.errors.email.length &&
        !this.errors.companyName.length &&
        !this.errors.phone.length &&
        !this.errors.address.length &&
        !this.errors.status.length
      );
    },
    goback() {
      this.$router.push("/customerlist");
    },

    async updateCustomer() {
      const isChanged =
        JSON.stringify(this.customer) !== JSON.stringify(this.originalCustomer);

      if (!isChanged) {
        this.$toast.error("No Changes Detected!");
        return;
      }
      if (!this.validateForm()) {
        console.log("Validation failed", this.errors);
        return;
      }
      try {
        const response = await api.put(`/customer/${this.$route.params.id}`, {
          companyName: this.customer.companyName,
          address: this.customer.address,
          email: this.customer.email,
          phone: this.customer.phone,
          status: this.customer.status,
        });

        this.$toast.success("Customer Updated Successfully!");

        console.log("updated:", response.data);

        this.customer = {
          companyName: "",
          email: "",
          phone: "",
          address: "",
          status: "",
        };
        this.$router.replace("/customerlist");
      } catch (err) {
        if (!err.response) {
          this.$toast.error("Network error Server may be down!");
          return;
        }

        const status = err.response.status;
        const message = err.response.data?.message;
        const errors = err.response.data.errors;

        if (status === 404) {
          this.$toast.error(message || "Not Found !");
         // this.$router.push("/customerlist");
        } else if (status === 400 && errors) {
          //alert(message || "Invalid request.");
          Object.keys(err.response.data.errors).forEach((key) => {
            this.errors[key.toLowerCase()] = err.response.data.errors[key]; // lowercase to match data keys
          });
        } else if (status === 403) {
          this.$toast.error(message || "You are not allowed !");
          this.$router.push("/customerlist");
        } else if (status === 401) {
          this.$toast.error("Sesson expired Please login again!");
          this.$router.push("/login");
        } else if (status === 400) {
          this.$toast.error(message || "Invalid Request !");
        } else {
          this.$toast.error("An unexpected error occcured!");
        }
      }
    },
    async fetchCustomer() {
      try {
        const response = await api.get(`/customer/${this.$route.params.id}`);

        this.customer = { ...response.data };

        // store original snapshot
        this.originalCustomer = { ...response.data };
      } catch (err) {
        if (!err.response) {
          this.$toast.error("Network error Server may be down!");
          return;
        }

        const status = err.response.status;
        const message = err.response.data?.message;

        if (status === 404) {
          this.$toast.error(message || "Not Found !");
          this.$router.push("/customerlist");
        } else if (status === 403) {
          this.$toast.error(message || "You are not allowed !");
          this.$router.push("/customerlist");
        } else if (status === 401) {
          this.$toast.error("Sesson expired Please login again!");
          this.$router.push("/login");
        } else {
          this.$toast.error("An unexpected error occcured!");
        }
      }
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
.form-card h2 {
  font-size: 1.5rem;
  font-weight: 600;
  color: #1e293b;
  margin-bottom: 5px;
}

@media (max-width: 480px) {
  .form-card {
    max-width: 90%;
    padding: 15px;
  }
}
.status-field {
  margin-top: 10px;
}

.status-toggle {
  display: flex;
  border-radius: 8px;
  overflow: hidden;
  border: 1px solid #e2e8f0;
  width: fit-content;
}

.toggle-btn {
  padding: 6px 18px;
  border: none;
  background: #f1f5f9;
  cursor: pointer;
  font-size: 0.9rem;
  color: #475569;
  transition: all 0.2s ease;
}

.toggle-btn:hover {
  background: #e2e8f0;
}

.toggle-btn.active {
  background: #22c55e;
  color: white;
}

.toggle-btn.inactive {
  background: #ef4444;
  color: white;
}
.status-buttons {
  display: flex;
  gap: 12px;
  cursor: pointer;
}

.status-active,
.status-inactive {
  display: inline-flex;
  align-items: center;
  gap: 4px;
  font-weight: 600;
  font-size: 0.85rem;
  color: #475569; 
}

.status-active::before,
.status-inactive::before {
  content: "";
  width: 6px;
  height: 6px;
  border-radius: 50%;
  display: inline-block;
  margin-right: 6px;
  background-color: #cbd5e1; /* default grey */
}

.status-active.selected {
  color: #2e7d32;
}

.status-active.selected::before {
  background-color: #2e7d32;
}

.status-inactive.selected {
  color: #d32f2f;
}

.status-inactive.selected::before {
  background-color: #d32f2f;
}
</style>
