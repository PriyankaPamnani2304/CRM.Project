<template>
  <div class="note-page">
    <div class="form-card">
      <h2>Create Note</h2>

      <div v-if="canCreate()">
        <BaseInput
          label="Note Content"
          v-model="note.content"
          :customClass="{
            'is-invalid': errors.content.length,
            
          }"
        />
        <div v-for="err in errors.content" :key="err" class="text-danger small">
          {{ err }}
        </div>
        <BaseInput
          label="Reminder Date"
          type="date"
          v-model="note.reminderDate"
          :customClass="{
            'is-invalid': errors.reminderdate.length,
            
          }"
        />
        <div
          v-for="err in errors.reminderdate"
          :key="err"
          class="text-danger small"
        >
          {{ err }}
        </div>
         <div>
          <label class="form-label"
            >Customer </label
          >

          <select
            v-model="note.customerId"
            class="form-control"
            :customClass="{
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
             {{ customer.status === "Inactive" ? "(Inactive — cannot select)" : "" }}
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
          <BaseButton class="btn btn-secondary" @click="goback"> Back </BaseButton>

          <BaseButton  class="btn btn-primary"  @click="createNote"> Create </BaseButton>
        </div>
      </div>

      <div v-else>
        <p>You do not have permission to create Notes.</p>
      </div>
    </div>
  </div>
</template>
<script>
import api from "@/services/api";
import BaseButton from "@/components/BaseButton.vue";
import BaseInput from "@/components/BaseInput.vue";
export default {
  name: "CreateNoteView",
  data() {
    return {
      note: {
        content: "",
        reminderDate: null,
        customerId: "",
      },
      errors: {
        content: [],
        reminderdate: [],
        customerid: [],
      },
      customers:[],
    };
  },
  components: {
    BaseButton,
    BaseInput,
  },
  computed: {
    role() {
      return this.$store.state.user.role;
    },
  },
  watch: {
    "note.content"() {
      this.errors.content = [];
    },
    "note.reminderDate"() {
      this.errors.reminderdate = [];
    },
    "note.customerId"() {
      this.errors.customerid = [];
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
      this.errors.content = [];
      this.errors.reminderdate = [];
      this.errors.customerid = [];

      if (!this.note.content.trim()) {
        this.errors.content.push("Content is required");
      }

      if (this.note.reminderDate) {
       
        const dateValue = new Date(this.note.reminderDate);
        if (isNaN(dateValue.getTime())) {
          this.errors.reminderdate.push("Reminder Date must be a valid date");
        }
      }

     if (!this.note.customerId) {
        this.errors.customerid.push("Customer is required");
      }

      return !this.errors.content.length && !this.errors.reminderdate.length && !this.errors.customerid.length ;
    },
    async createNote() {
      if (!this.validateForm()) {
        console.log("Validation failed", this.errors);
        return;
      }
      try {
        const response = await api.post("/note", {
          content: this.note.content,
          customerId: this.note.customerId,
          reminderDate: this.note.reminderDate || null,
        });

        this.$toast.success("Note Created Successfully!");

        console.log("Created:", response.data);

        this.note = {
          content: "",
          reminderDate: null,
          customerId: "",
        };
        this.$router.replace("/notelist");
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
        } else if (status === 404) {
         this.$toast.error(message || "Customer not found!");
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
    goback() {
      this.$router.push("/notelist");
    },
  },
};
</script>
<style scoped>
note-page {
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
.form-control {
  appearance: auto;
  -webkit-appearance: auto;
  -moz-appearance: auto;
}
</style>
