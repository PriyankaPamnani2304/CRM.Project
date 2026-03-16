<template>
  <div class="customer-page">
    <div class="form-card">
      <h2>Create Customer</h2>

      <div v-if="canCreate()">
        <BaseInput
          label="Customer Name"
          v-model="customer.companyName"
          :customClass="{
            'is-invalid': errors.companyname.length,
          }"
        />
        <div
          v-for="err in errors.companyname"
          :key="err"
          class="text-danger small"
        >
          {{ err }}
        </div>
        <BaseInput
          label="Email"
          v-model="customer.email"
          :customClass="{
            'is-invalid': errors.email.length,
          }"
        />
        <div v-for="err in errors.email" :key="err" class="text-danger small">
          {{ err }}
        </div>
        <BaseInput
          label="Phone"
          v-model="customer.phone"
          :customClass="{
            'is-invalid': errors.phone.length,
          }"
        />
        <div v-for="err in errors.phone" :key="err" class="text-danger small">
          {{ err }}
        </div>

        <BaseInput
          label="Address"
          v-model="customer.address"
          :customClass="{
            'is-invalid': errors.address.length,
          }"
        />
        <div v-for="err in errors.address" :key="err" class="text-danger small">
          {{ err }}
        </div>

        <div class="button-group">
          <BaseButton class="btn btn-secondary" @click="goback">
            Cancel
          </BaseButton>

          <BaseButton class="btn btn-primary" @click="createCustomer">
            Create
          </BaseButton>
        </div>
      </div>

      <div v-else>
        <p>You do not have permission to create customers.</p>
      </div>
    </div>
  </div>
</template>

<script>
import api from "@/services/api";
import BaseInput from "@/components/BaseInput.vue";
import BaseButton from "@/components/BaseButton.vue";
export default {
  name: "CreateCustomerView",
  components: {
    BaseButton,
    BaseInput,
  },
  data() {
    return {
      customer: {
        companyName: "",
        email: "",
        phone: "",
        address: "",
      },
      errors: {
        companyname: [],
        email: [],
        phone: [],
        address: [],
      },
    };
  },
  computed: {
    role() {
      return this.$store.state.user?.role;
    },
  },
  watch: {
    "customer.email"() {
      this.errors.email = [];
    },
    "customer.companyName"() {
      this.errors.companyname = [];
    },
    "customer.phone"() {
      this.errors.phone = [];
    },
    "customer.address"() {
      this.errors.address = [];
    },
  },

  methods: {
    canCreate() {
      return ["Admin", "SalesRep"].includes(this.role);
    },
    validateForm() {
      this.errors.companyname = [];
      this.errors.email = [];
      this.errors.phone = [];
      this.errors.address = [];

      if (!this.customer.companyName.trim()) {
        this.errors.companyname.push("Company name is required");
      }

      // ✅ Email
      if (!this.customer.email.trim()) {
        this.errors.email.push("Email is required");
      } else if (!/\S+@\S+\.\S+/.test(this.customer.email)) {
        this.errors.email.push("Invalid email format");
      }
      const phoneRegex = /^\+?[0-9]{10,15}$/;

      // ✅ Phone
      if (!this.customer.phone.trim()) {
        this.errors.phone.push("Phone is required");
      } else if (!phoneRegex.test(this.customer.phone)) {
        this.errors.phone.push("Enter a valid phone number");
      }

      if (this.customer.address && typeof this.customer.address !== "string") {
        this.errors.address.push("Address must be text");
      }

      return (
        !this.errors.email.length &&
        !this.errors.companyname.length &&
        !this.errors.phone.length &&
        !this.errors.address.length
      );
    },

    async createCustomer() {
      if (!this.validateForm()) {
        console.log("Validation failed", this.errors);
        return;
      }
      try {
        const response = await api.post("/customer", {
          companyName: this.customer.companyName,
          address: this.customer.address,
          email: this.customer.email,
          phone: this.customer.phone,
        });

        this.$toast.success("Customer Created Successfully!");

        console.log("Created:", response.data);

        this.customer = {
          companyName: "",
          email: "",
          phone: "",
          address: "",
        };
        this.$router.replace("/customerlist");
      } catch (err) {
        if (err.response) {
          const status = err.response.status;
          const message = err.response.data?.message;
          const errors = err.response.data.errors;

          if (status === 403) {
            this.$toast.error(message || "You are not allowed !");
          } else if (status === 400 && message) {
            this.$toast.error(message || "Invalid Request !");
          } else if (status === 400 && errors) {
            //alert(message || "Invalid request.");
            Object.keys(err.response.data.errors).forEach((key) => {
              this.errors[key.toLowerCase()] = err.response.data.errors[key]; // lowercase to match data keys
            });
          } else if (status === 401) {
            this.$toast.error("Sesson expired Please login again!");
            this.$router.push("/login");
          } else {
            this.$toast.error("An unexpected error occcured!");
          }
        } else {
          this.$toast.error("Network error Server may be down!");
        }
      }
    },
    goback() {
      this.$router.back();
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
</style>
