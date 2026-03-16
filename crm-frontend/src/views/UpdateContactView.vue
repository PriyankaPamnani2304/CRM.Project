<template>
  <div class="contact-page">
    <div class="form-card">
      <h2>Update Contact</h2>

      <div v-if="canCreate()">
        <BaseInput
          label="Contact Name"
          v-model="contact.name"
          :class="{
            'is-invalid': errors.name.length,
            'is-valid': !errors.name.length && contact.name,
          }"
        />
        <div v-for="err in errors.name" :key="err" class="text-danger small">
          {{ err }}
        </div>
        <BaseInput
          label="Email"
          v-model="contact.email"
          :class="{
            'is-invalid': errors.email.length,
            'is-valid': !errors.email.length && contact.email,
          }"
        />
        <div v-for="err in errors.email" :key="err" class="text-danger small">
          {{ err }}
        </div>
        <BaseInput
          label="Phone"
          v-model="contact.phone"
          :class="{
            'is-invalid': errors.phone.length,
            'is-valid': !errors.phone.length && contact.phone,
          }"
        />
        <div v-for="err in errors.phone" :key="err" class="text-danger small">
          {{ err }}
        </div>
        <BaseInput
          label="Position"
          v-model="contact.position"
          :class="{
            'is-invalid': errors.position.length,
            'is-valid': !errors.position.length && contact.position,
          }"
        />
        <div
          v-for="err in errors.position"
          :key="err"
          class="text-danger small"
        >
          {{ err }}
        </div>

        <div class="button-group">
          <BaseButton class="btn btn-secondary" @click="goback">
            Cancel
          </BaseButton>

          <BaseButton class="btn btn-primary" @click="updateContact">
            Update
          </BaseButton>
        </div>
      </div>

      <div v-else>
        <p>You do not have permission to update contact.</p>
      </div>
    </div>
  </div>
</template>
<script>
import api from "@/services/api";
import BaseButton from "@/components/BaseButton.vue";
import BaseInput from "@/components/BaseInput.vue";
export default {
  name: "UpdateContactView",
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
      },
      errors: {
        name: [],
        email: [],
        phone: [],
        position: [],
      },
    };
  },
  computed: {
    role() {
      return this.$store.state.user.role;
    },
  },
  mounted() {
     if (this.canCreate()) {
    this.fetchContact();
  }
  },
  watch: {
    "contact.email"() {
      this.errors.email = [];
    },
    "contact.name"() {
      this.errors.companyName = [];
    },
    "contact.phone"() {
      this.errors.phone = [];
    },
    "contact.position"() {
      this.errors.address = [];
    },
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

      if (!this.contact.name.trim()) {
        this.errors.name.push("Contact name is required");
      }

      // ✅ Email
      if (!this.contact.email.trim()) {
        this.errors.email.push("Email is required");
      } else if (!/\S+@\S+\.\S+/.test(this.contact.email)) {
        this.errors.email.push("Invalid email format");
      }
      if (this.contact.position && typeof this.contact.position !== "string") {
        this.errors.position.push("Position must be text");
      }

      const phoneRegex = /^\+?[0-9]{10,15}$/;
      if (this.contact.phone && !phoneRegex.test(this.contact.phone)) {
        this.errors.phone.push("Enter a valid phone number");
      }

      return (
        !this.errors.email.length &&
        !this.errors.name.length &&
        !this.errors.phone.length &&
        !this.errors.position.length
      );
    },

    async updateContact() {
      const isChanged =
        JSON.stringify(this.contact) !== JSON.stringify(this.originalContact);

      if (!isChanged) {
        this.$toast.error("No Changes Detected!");
        return;
      }
      if (!this.validateForm()) {
        console.log("Validation failed", this.errors);
        return;
      }

      try {
        const response = await api.put(`/contact/${this.$route.params.id}`, {
          name: this.contact.name,
          position: this.contact.position,
          email: this.contact.email,
          phone: this.contact.phone,
        });

        this.$toast.success("Contact Updated Successfully!");
        console.log("updated:", response.data);

        this.contact = {
          name: "",
          email: "",
          phone: "",
          position: "",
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

        if (status === 404) {
          this.$toast.error(message || "Not Found !");
          this.$router.push("/contactlist");
        } else if (status === 403) {
          this.$toast.error(message || "You are not allowed !");
          this.$router.push("/contactlist");
        } else if (status === 401) {
          this.$toast.error("Sesson expired Please login again!");
          this.$router.push("/login");
        } else if (status === 400 && message) {
          this.$toast.error(message || "Invalid Request !");
        } else if (status === 400 && error) {
          Object.keys(err.response.data.errors).forEach((key) => {
            this.errors[key.toLowerCase()] = err.response.data.errors[key]; // lowercase to match data keys
          });
        } else {
          this.$toast.error("An unexpected error occcured!");
        }
      }
    },
    async fetchContact() {
      try {
        const response = await api.get(`/contact/${this.$route.params.id}`);

        this.contact = { ...response.data };
        this.originalContact = { ...response.data };
      } catch (err) {
        if (!err.response) {
          alert("Cannot connect to server.");
          return;
        }

        const status = err.response.status;
        const message = err.response.data?.message;

        if (status === 404) {
          this.$toast.error(message || "Not Found !");
          this.$router.push("/contactlist");
        } else if (status === 403) {
         this.$toast.error(message || "You are not allowed !");
          this.$router.push("/contactlist");
        } else if (status === 401) {
          this.$toast.error("Sesson expired Please login again!");
          this.$router.push("/login");
        } else {
         this.$toast.error("An unexpected error occcured!");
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
.contact-page {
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
</style>
